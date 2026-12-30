# Source audit batch 1
Pinned historical application revision: 891f4d30df01198ff995c2a65cba5cbddb1741d6. Source presence only; no runtime validation. Original technique inventory remains unchanged.

| Technique ID | Finding | Pinned source | Limitation |
|---|---|---|---|
| 14 FlashAttention | Explicit opt-in flag for 27B GPU placement | [Brain.cs 287–292](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Brain.cs#L287-L292) | Actual backend kernel unverified |
| 23 KV-cache quantization | Explicit q8_0 K/V flags for 27B GPU placement | same | Actual memory and quality unmeasured |
| 84 Voice activity detection | Verified Silero model loaded, CPU detector configured and used for speech segmentation | [Voice.cs 235–286](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Voice.cs#L235-L286) | Accuracy and latency unverified |
| 85 Adaptive endpointing | Fixed silence and maximum-duration endpoint rules present | same | Adaptive policy not established |
| 113 Execution-provider routing | CPU/Vulkan device selection and offload flags | [Brain.cs 265–295](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Brain.cs#L265-L295) | Not proof of ONNX provider routing or NPU |
| 152 Backpressure | Capture callback TryWrite failure retires continuity instead of blocking | [Streaming.cs 160–225](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Streaming.cs#L160-L225) | Fail-fast overload handling, not general upstream flow control |
| 153 Bounded queues | Channel capacity 64; overflow fails utterance | same | Memory/latency under sustained load unmeasured |
| 157 Deadline propagation | Linked request deadline and caller cancellation | [Brain.cs 533–586](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Brain.cs#L533-L586) | End-to-end propagation unverified |
| 160 Generation-based cancellation | Route identity fences in capture and generation checks in inference | [Voice.cs 159–211](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Voice.cs#L159-L211), [Brain.cs 428–438](https://github.com/Drewlized/Godview/blob/891f4d30df01198ff995c2a65cba5cbddb1741d6/src/Brain.cs#L428-L438) | Effect-boundary coverage unverified |

## Discrepancies requiring resolution
- Pinned Streaming.cs instantiates MicrophoneFilter with output reference and applies configurable gain. Inspect filter and actual call path before deciding whether it violates the owner requirement for no unnecessary extra processing. Do not change OBS or Windows settings. Record the finding in the execution ledger.
- TaskOrchestration.cs returned HTTP 404 at the pinned revision despite the knowledge source map naming it. Do not treat the link as verified; resolve revision/path mismatch before effect-admission audit.
- 9 techniques examined, 191 remain. Configuration flags and related mechanisms are not full implementation verification. No runtime tests executed.
