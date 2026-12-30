"""Inspect hand landmarks in an image. Requires MediaPipe and a Hand Landmarker model."""
import argparse
import json
import mediapipe as mp
from mediapipe.tasks import python
from mediapipe.tasks.python import vision


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--model", required=True, help="Path to hand_landmarker.task")
    parser.add_argument("--image", required=True, help="Path to a local test image")
    args = parser.parse_args()
    options = vision.HandLandmarkerOptions(
        base_options=python.BaseOptions(model_asset_path=args.model),
        running_mode=vision.RunningMode.IMAGE,
        num_hands=1,
    )
    image = mp.Image.create_from_file(args.image)
    with vision.HandLandmarker.create_from_options(options) as detector:
        result = detector.detect(image)
    hands = [
        [{"x": p.x, "y": p.y, "z": p.z} for p in hand]
        for hand in result.hand_landmarks
    ]
    print(json.dumps({"width": image.width, "height": image.height, "hands": hands}))


if __name__ == "__main__":
    main()
