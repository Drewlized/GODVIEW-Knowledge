# Implementation opportunity register — all 200 techniques

New engineering recommendations, not recovered original descriptions or verified implementation status. Each action is conditional on current source, reservation, compatibility and measurable benefit. P1 means investigate for near-term application, not mandatory implementation; P2 means conditional or deferred. Preserve safety and avoid redundant work.

| ID | Original technique | Proposed action | Priority |
|---|---|---|---|
| 1 | Mixture of Experts | Select supported MoE models; measure total residency | P2 |
| 2 | State-space models | Evaluate compatible SSM models | P2 |
| 3 | Linear attention | Evaluate native linear-attention models | P2 |
| 4 | Sparse attention | Evaluate supported sparse attention | P2 |
| 5 | Grouped-query attention | Select GQA models and measure KV memory | P2 |
| 6 | Multi-head latent attention | Evaluate MLA-capable runtime | P2 |
| 7 | Recurrent transformers | Compare recurrent model candidates | P2 |
| 8 | Adaptive computation time | Bound reasoning effort by task complexity | P2 |
| 9 | Early-exit networks | Evaluate supported early-exit models | P2 |
| 10 | Neuro-symbolic architecture | Combine deterministic rules with model proposals | P2 |
| 11 | Speculative decoding | Enable supported draft decoding on matched models | P2 |
| 12 | Medusa decoding | Defer Medusa unless runtime supports heads | P2 |
| 13 | Multi-token prediction | Evaluate native multi-token prediction | P2 |
| 14 | FlashAttention | Verify existing flash-attention flag and kernel | P2 |
| 15 | Flash-Decoding | Evaluate backend flash-decoding support | P2 |
| 16 | PagedAttention | Evaluate paged KV backend if contention warrants | P2 |
| 17 | Continuous batching | Evaluate existing parallel slots under load | P2 |
| 18 | Prefix caching | Reuse stable prompt prefixes without cross-user leakage | P1 |
| 19 | Disaggregated inference | Defer distributed prefill unless local bottleneck warrants | P2 |
| 20 | Chunked prefill | Evaluate chunked prefill for interactive latency | P2 |
| 21 | Weight quantization | Compare verified quantized weights | P1 |
| 22 | Activation quantization | Evaluate supported activation precision | P2 |
| 23 | KV-cache quantization | Tune existing KV quantization against quality | P1 |
| 24 | Knowledge distillation | Evaluate distilled models offline | P2 |
| 25 | Structured pruning | Use validated pruned models only | P2 |
| 26 | Unstructured sparsity | Evaluate sparse kernels only if supported | P2 |
| 27 | Low-rank factorization | Evaluate low-rank model variants | P2 |
| 28 | Mixed-precision inference | Compare supported mixed precision | P2 |
| 29 | Quantization-aware training | Offline QAT only if needed | P2 |
| 30 | Neural architecture search | Defer architecture search | P2 |
| 31 | Streaming visual tokenization | Incrementally encode changed visual regions | P2 |
| 32 | Temporal feature reuse | Reuse fresh features with invalidation | P1 |
| 33 | Dynamic token pruning | Evaluate model-supported token pruning | P2 |
| 34 | Token merging | Evaluate model-supported token merging | P2 |
| 35 | Foveated perception | Implement ROI plus periodic full refresh | P1 |
| 36 | Event-driven recognition | Trigger OCR/inference on relevant changes | P1 |
| 37 | Multiscale feature pyramids | Use coarse-to-fine image pyramid | P2 |
| 38 | Temporal attention | Evaluate temporal model support | P2 |
| 39 | Motion-compensated inference | Reuse motion-aligned features with confidence | P2 |
| 40 | Adaptive keyframe selection | Select keyframes on change and age | P1 |
| 41 | Optical flow | Track motion between detections | P2 |
| 42 | Kalman filtering | Smooth tracked target with uncertainty bounds | P2 |
| 43 | Particle filtering | Evaluate particle filters for ambiguous tracks | P2 |
| 44 | Appearance embeddings | Match appearance with fresh identity checks | P2 |
| 45 | Track-by-detection | Associate detections across frames | P1 |
| 46 | Occlusion reasoning | Invalidate occluded targets | P2 |
| 47 | Scene graphs | Represent window/control relationships | P2 |
| 48 | Visual SLAM adaptation | Adapt mapping concepts to desktop geometry only | P2 |
| 49 | Visual servoing | Close loop on verified cursor/target state | P1 |
| 50 | Spatiotemporal correspondence | Associate target across time and displays | P2 |
| 51 | Real-time action chunking | Execute short validated action sequences | P1 |
| 52 | Masked action chunking | Evaluate masked sequences in sandbox | P2 |
| 53 | Model predictive control | Replan from observed state each step | P2 |
| 54 | Inverse kinematics | Not needed for desktop unless physical robotics scope | P2 |
| 55 | Minimum-jerk trajectories | Smooth pointer motion without delaying stop | P2 |
| 56 | S-curve motion profiles | Bound pointer acceleration and jerk | P2 |
| 57 | Behavior trees | Implement reusable verified behavior trees | P1 |
| 58 | Hierarchical task planning | Decompose tasks with dependencies | P1 |
| 59 | Action primitives | Expose typed scoped action primitives | P1 |
| 60 | Digital proprioception | Observe actual cursor/window/effect state | P1 |
| 61 | World models | Maintain compact observed desktop state | P2 |
| 62 | Latent dynamics models | Evaluate predictive state model offline | P2 |
| 63 | Counterfactual simulation | Simulate reversible plans without effects | P2 |
| 64 | Predictive coding | Use prediction errors to trigger refresh | P2 |
| 65 | Active inference | Research only until measurable desktop use | P2 |
| 66 | Monte Carlo tree search | Evaluate bounded search on disposable tasks | P2 |
| 67 | Beam search planning | Compare bounded plan candidates | P2 |
| 68 | Receding-horizon planning | Replan after each changed observation | P1 |
| 69 | Causal inference | Distinguish correlation from verified effect | P2 |
| 70 | Temporal abstraction | Group reusable subtask abstractions | P2 |
| 71 | Attention sinks | Evaluate supported attention-sink context | P2 |
| 72 | Episodic memory | Store consented episodic records | P1 |
| 73 | Semantic memory | Store sourced semantic facts | P1 |
| 74 | Procedural memory | Store verified reusable workflows | P1 |
| 75 | Hierarchical memory | Separate working and durable memory | P2 |
| 76 | Retrieval-augmented generation | Retrieve relevant authorized evidence | P1 |
| 77 | Graph retrieval | Evaluate relationship graph only if useful | P2 |
| 78 | Context distillation | Summarize with provenance and uncertainty | P2 |
| 79 | Memory consolidation | Deduplicate and expire memory safely | P2 |
| 80 | Temporal retrieval | Retrieve by event time and relevance | P2 |
| 81 | Streaming transducers | Compare streaming recognizer on frozen audio | P1 |
| 82 | Cache-aware acoustic inference | Evaluate cache-aware supported ASR | P2 |
| 83 | Incremental decoding | Emit revision-fenced partials | P1 |
| 84 | Voice activity detection | Preserve verified VAD and measure boundaries | P1 |
| 85 | Adaptive endpointing | Adapt endpoint thresholds only with evidence | P1 |
| 86 | Full-duplex interaction | Keep capture and playback independent | P1 |
| 87 | Barge-in detection | Cancel playback on verified interruption | P1 |
| 88 | Streaming neural synthesis | Stream bounded TTS PCM | P1 |
| 89 | Phoneme-aware synthesis | Evaluate pronunciation support | P2 |
| 90 | Timestamp alignment | Preserve monotonic audio timestamps | P1 |
| 91 | Kernel fusion | Profile supported fused kernels | P2 |
| 92 | CUDA graphs | Evaluate CUDA graphs only on compatible runtime | P2 |
| 93 | Tensor-core acceleration | Measure tensor-core placement | P2 |
| 94 | Asynchronous GPU streams | Overlap independent GPU work | P2 |
| 95 | GPU-resident pipelines | Avoid unnecessary GPU readback | P1 |
| 96 | Persistent kernels | Defer custom persistent kernels until profile | P2 |
| 97 | Memory coalescing | Profile contiguous memory access | P2 |
| 98 | Warp specialization | Defer custom warp kernels | P2 |
| 99 | Tensor tiling | Evaluate backend tiling | P2 |
| 100 | Double buffering | Use bounded double buffering with freshness | P1 |
| 101 | SIMD vectorization | Vectorize measured conversion hot paths | P1 |
| 102 | Profile-guided optimization | Measure .NET PGO settings | P2 |
| 103 | Link-time optimization | Evaluate native LTO only for owned modules | P2 |
| 104 | Cache-aware algorithms | Improve locality in profiled loops | P2 |
| 105 | Branch reduction | Remove measured unpredictable branches | P2 |
| 106 | Structure of arrays | Compare array layouts in hot loops | P2 |
| 107 | Allocation pooling | Pool buffers with explicit ownership | P1 |
| 108 | Escape analysis | Reduce escaping allocations by profiling | P2 |
| 109 | Function multiversioning | Use runtime CPU feature dispatch if needed | P2 |
| 110 | Superoptimization | Defer superoptimization | P2 |
| 111 | Graph partitioning | Inspect actual provider partitioning | P2 |
| 112 | Static-shape specialization | Use fixed shapes where compatible | P2 |
| 113 | Execution-provider routing | Verify existing CPU/Vulkan routing | P1 |
| 114 | Hardware-aware quantization | Compare precision by device and quality | P2 |
| 115 | Operator substitution | Replace unsupported operators only with equivalence | P2 |
| 116 | Accelerator admission control | Admit models against measured dynamic budgets | P1 |
| 117 | Asynchronous device execution | Overlap independent device work | P2 |
| 118 | Model residency scheduling | Reuse resident models and retire safely | P1 |
| 119 | Hardware-aware architecture search | Defer hardware architecture search | P2 |
| 120 | Dynamic workload migration | Migrate optional workloads only at safe boundaries | P2 |
| 121 | Early fusion | Evaluate early fusion on matched inputs | P2 |
| 122 | Late fusion | Combine independent UIA/OCR/vision evidence | P1 |
| 123 | Cross-modal attention | Evaluate supported cross-modal models | P2 |
| 124 | Shared embedding spaces | Compare shared embeddings with privacy scope | P2 |
| 125 | Audio-visual synchronization | Align audio and visual observations by timestamp | P1 |
| 126 | Modality-specific experts | Route modality-specific specialists | P2 |
| 127 | Multimodal contrastive learning | Offline contrastive training only if justified | P2 |
| 128 | Temporal grounding | Ground references in current observation time | P1 |
| 129 | Cross-modal verification | Verify action effects with independent modality | P1 |
| 130 | Adaptive modality selection | Choose cheapest sufficient permitted modality | P1 |
| 131 | Supervised fine-tuning | Offline supervised tuning only with approved data | P2 |
| 132 | LoRA | Evaluate LoRA on frozen holdout | P2 |
| 133 | QLoRA | Evaluate QLoRA if memory constrained | P2 |
| 134 | Imitation learning | Learn consented demonstrations in sandbox | P2 |
| 135 | Offline reinforcement learning | Offline RL only in isolated simulation | P2 |
| 136 | Curriculum learning | Sequence training fixtures by difficulty | P2 |
| 137 | Active learning | Request examples for uncertain cases | P2 |
| 138 | Self-supervised learning | Defer self-supervised training | P2 |
| 139 | Contrastive learning | Evaluate offline contrastive datasets | P2 |
| 140 | Continual learning | No uncontrolled production self-training | P2 |
| 141 | Verifier-guided generation | Validate structured model proposals | P1 |
| 142 | Self-consistency | Compare bounded independent reasoning samples | P2 |
| 143 | Process supervision | Offline process labels only | P2 |
| 144 | Outcome supervision | Score verified outcomes | P2 |
| 145 | Test-time computation | Allocate bounded extra reasoning to hard tasks | P2 |
| 146 | Hierarchical reasoning | Use hierarchical task decomposition | P2 |
| 147 | Constraint solving | Apply deterministic constraints before dispatch | P1 |
| 148 | Program synthesis | Generate code only in isolated engineering workflow | P2 |
| 149 | Symbolic planning | Use typed symbolic plans for known workflows | P2 |
| 150 | Adaptive model cascades | Escalate from cheap model only when needed | P1 |
| 151 | Earliest deadline first | Prioritize deadlines without starving safety | P2 |
| 152 | Backpressure | Preserve fail-fast audio continuity | P1 |
| 153 | Bounded queues | Bound queues by bytes and age | P1 |
| 154 | Latest-frame scheduling | Replace stale visual frames only | P1 |
| 155 | Work stealing | Evaluate worker balancing if profile warrants | P2 |
| 156 | Priority isolation | Isolate cancellation and UI from inference | P1 |
| 157 | Deadline propagation | Propagate deadlines across owned operations | P1 |
| 158 | Lock-free data structures | Use lock-free structures only with proof | P2 |
| 159 | Read-copy-update | Evaluate immutable snapshots before RCU | P2 |
| 160 | Generation-based cancellation | Fence retired generations at effect boundary | P1 |
| 161 | QUIC multiplexing | Defer QUIC unless remote transport needed | P2 |
| 162 | WebRTC media transport | Defer WebRTC unless approved media feature | P2 |
| 163 | Zero-copy IPC | Measure copy cost before IPC redesign | P2 |
| 164 | Shared-memory ring buffers | Use bounded shared memory only with ownership proof | P2 |
| 165 | Delta encoding | Encode changed regions where useful | P2 |
| 166 | Adaptive bitrate | Adapt remote bitrate only if authorized | P2 |
| 167 | Connection pooling | Reuse scoped HTTP connections | P1 |
| 168 | Binary serialization | Use versioned typed serialization if justified | P2 |
| 169 | Jitter buffering | Bound jitter only for actual network media | P2 |
| 170 | Application-level flow control | Apply explicit producer/consumer flow limits | P1 |
| 171 | Semantic entropy | Evaluate uncertainty across model samples | P2 |
| 172 | Conformal prediction | Calibrate coverage on frozen holdout | P2 |
| 173 | Selective prediction | Abstain on uncertain commands | P1 |
| 174 | Out-of-distribution detection | Detect unsupported inputs and stale targets | P2 |
| 175 | Confidence calibration | Calibrate confidence per task | P1 |
| 176 | Circuit breakers | Isolate repeated provider failures | P1 |
| 177 | Watchdog supervision | Supervise owned workers and recover boundedly | P1 |
| 178 | Fault injection | Inject device and provider failures | P1 |
| 179 | Systematic concurrency testing | Exercise cancellation and retirement races | P1 |
| 180 | Formal model checking | Model-check critical admission state if feasible | P2 |
| 181 | Abstract syntax tree transformation | Use Roslyn AST for scoped refactors | P2 |
| 182 | Compiler intermediate representation analysis | Inspect compiler IR only for measured hot paths | P2 |
| 183 | Counterexample-guided synthesis | Use counterexamples to refine isolated fixes | P2 |
| 184 | Symbolic execution | Explore symbolic checks for critical state | P2 |
| 185 | Differential testing | Compare baseline and candidate behavior | P1 |
| 186 | Property-based testing | Generate invariant-driven fixtures | P1 |
| 187 | Mutation testing | Evaluate test sensitivity with mutations | P2 |
| 188 | Automated program repair | Apply reviewed fixes, never autonomous production edits | P2 |
| 189 | Genetic improvement | Defer genetic code search | P2 |
| 190 | Translation validation | Check semantic equivalence after transformations | P2 |
| 191 | Neuromorphic processing | Defer neuromorphic hardware | P2 |
| 192 | Spiking neural networks | Defer spiking models | P2 |
| 193 | Reservoir computing | Defer reservoir models | P2 |
| 194 | Liquid neural networks | Defer liquid networks | P2 |
| 195 | Differentiable programming | Offline differentiable experiments only | P2 |
| 196 | Evolutionary architecture search | Defer evolutionary architecture search | P2 |
| 197 | Bayesian optimization | Tune bounded parameters on development set | P2 |
| 198 | Pareto optimization | Compare accuracy latency memory Pareto frontier | P1 |
| 199 | Digital twin simulation | Use disposable desktop simulation fixtures | P1 |
| 200 | Self-healing architecture | Implement bounded supervised recovery, not self-modifying code | P1 |
