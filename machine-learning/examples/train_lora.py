"""Train an opt-in local text adapter using the synthetic GODVIEW example."""
import argparse
import json
import os
from pathlib import Path


def read_split(path):
    rows = []
    for line in path.read_text(encoding="utf-8").splitlines():
        if line.strip():
            row = json.loads(line)
            if not row.get("id") or not row.get("group"):
                raise ValueError("Every record needs an id and group")
            messages = row.get("messages")
            if not isinstance(messages, list) or [m.get("role") for m in messages] != ["user", "assistant"]:
                raise ValueError("Expected one user and one assistant message")
            if any(not isinstance(m.get("content"), str) or not m["content"].strip() for m in messages):
                raise ValueError("Messages must contain text")
            rows.append(row)
    if not rows:
        raise ValueError("Empty dataset")
    return rows


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--model-dir", required=True, type=Path)
    parser.add_argument("--output-dir", required=True, type=Path)
    parser.add_argument("--steps", type=int, default=20)
    args = parser.parse_args()
    if not args.model_dir.is_dir() or args.steps < 1:
        parser.error("Provide an existing local model directory and positive steps")
    if args.output_dir.exists() and any(args.output_dir.iterdir()):
        parser.error("Output directory must be empty")
    data = Path(__file__).resolve().parent / "data"
    train = read_split(data / "train.jsonl")
    validation = read_split(data / "validation.jsonl")
    combined = train + validation
    if len({r["id"] for r in combined}) != len(combined):
        parser.error("Duplicate record IDs")
    if {r["group"] for r in train} & {r["group"] for r in validation}:
        parser.error("Scenario group overlaps between splits")

    # Set before importing Hugging Face libraries. The model must already exist.
    os.environ["HF_HUB_OFFLINE"] = "1"
    os.environ["HF_DATASETS_OFFLINE"] = "1"
    os.environ["HF_HUB_DISABLE_TELEMETRY"] = "1"
    from datasets import Dataset
    from peft import LoraConfig
    from transformers import AutoModelForCausalLM, AutoTokenizer
    from trl import SFTConfig, SFTTrainer

    model_path = str(args.model_dir.resolve())
    tokenizer = AutoTokenizer.from_pretrained(model_path, local_files_only=True, trust_remote_code=False)
    if not tokenizer.chat_template:
        parser.error("The tokenizer must provide a chat template")
    if tokenizer.pad_token is None:
        tokenizer.pad_token = tokenizer.eos_token
    model = AutoModelForCausalLM.from_pretrained(model_path, local_files_only=True, trust_remote_code=False)
    def dataset(rows):
        return Dataset.from_list([{"messages": row["messages"]} for row in rows])

    config = SFTConfig(
        output_dir=str(args.output_dir), max_steps=args.steps,
        per_device_train_batch_size=1, per_device_eval_batch_size=1,
        gradient_accumulation_steps=4, learning_rate=0.0002,
        save_strategy="no", eval_strategy="no", report_to="none",
        seed=42, data_seed=42,
    )
    trainer = SFTTrainer(
        model=model, args=config, processing_class=tokenizer,
        train_dataset=dataset(train), eval_dataset=dataset(validation),
        peft_config=LoraConfig(r=8, lora_alpha=16, lora_dropout=0.05, task_type="CAUSAL_LM"),
    )
    before = trainer.evaluate()
    trainer.train()
    after = trainer.evaluate()
    trainer.save_model(str(args.output_dir))
    (args.output_dir / "evaluation.json").write_text(
        json.dumps({"before": before, "after": after, "steps": args.steps,
                    "model_directory": model_path}, indent=2), encoding="utf-8")


if __name__ == "__main__":
    main()
