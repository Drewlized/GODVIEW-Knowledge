# Coordinate spaces

![Example of mapping a captured point to a desktop display](../../../visuals/topics/coordinates.svg)

## Identify the coordinate system

An image point is relative to the captured image. A desktop point is relative to the Windows virtual desktop. The left or upper monitor can have a negative origin. A thumbnail or padded region needs its own bounds and transform.

For aligned axes and a full image of width w and height h mapped to a desktop rectangle at (X, Y) with size (W, H), use

    x = X + u * W / w
    y = Y + v * H / h

For an image of 960 × 540 mapped to a 1920 × 1080 display at (−1920, 0), image point (480, 270) maps to desktop point (−960, 540). Check bounds first. Crops, rotation and DPI virtualization require the appropriate transform. Recheck the display and window after a change.

## GODVIEW connection

[ScreenText.SceneWords](https://github.com/Drewlized/Godview/blob/main/src/ScreenText.cs) expresses OCR rectangles in a 0–1000 image coordinate space. These values are not Windows desktop coordinates. The interaction path must map them using the current capture bounds and verify the target before input. See the [capture tutorial](README.md) and [Windows guide](../windows/README.md).

The [linked example](https://github.com/ClementineY/inside-skydive/blob/main/research/02-capture-and-inference/01-screen-capture-and-webrtc.md) motivated the presentation. This diagram and numerical example are original GODVIEW teaching material. The example is not evidence of Skydive internals.
