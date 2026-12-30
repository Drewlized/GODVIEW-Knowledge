# Local text adapter experiment

This opt-in example trains a small text-only LoRA adapter on synthetic descriptions of visible controls. It does not train a vision encoder or change GODVIEW. The tiny dataset is for checking the workflow, not proving model quality.

## Check the examples

From the repository root run `node machine-learning/tools/check-dataset.cjs`. Each record has an ID, a scenario group and a conversation. Related scenarios must stay in one split.

## Train locally

Use Python 3.11 in a separate virtual environment. Install a suitable PyTorch build for your hardware using the [PyTorch instructions](https://pytorch.org/get-started/locally/), then install the example dependencies with `python -m pip install -r machine-learning/examples/requirements.txt`. This downloads packages. Review the [model card](https://huggingface.co/Qwen/Qwen3-0.6B) and obtain the model files in a local directory separately.

Run the following from the repository root with the local model directory substituted. Training can use significant RAM or GPU memory and electricity. The script loads only local model files and refuses to overwrite a nonempty output directory.

```powershell
python machine-learning/examples/train_lora.py --model-dir C:\\Models\\Qwen3-0.6B --output-dir C:\\Models\\godview-lora-run
```

The script evaluates the held-out split before and after training and saves the adapter and metrics in the output directory. Validation loss is a workflow signal. Evaluate task correctness on a larger independent set before considering integration. The example has not been trained on a real model in this repository.

## Integrate only after evaluation

Record the base model revision, dependency versions, dataset provenance and hardware. Compare task success and latency on unseen cases. A saved PEFT adapter requires a compatible base and runtime. Test any conversion to the application's local runtime separately.
