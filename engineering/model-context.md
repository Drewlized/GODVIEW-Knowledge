# Local visual evidence and conversation context

[Pages 16](../archive/expanded-2026-12-29/pages/016.md) and [74](../archive/expanded-2026-12-29/pages/074.md) propose persistent model sessions and context compression. [Page 157](../archive/expanded-2026-12-29/pages/157.md) separates sensory observations and working memory. [Page 264](../archive/expanded-2026-12-29/pages/264.md) explains selective retrieval and explicitly qualifies the illustrative reduction. [Windows OCR lines](https://learn.microsoft.com/en-us/uwp/api/windows.media.ocr.ocrresult.lines?view=winrt-20348) provide the line boundaries for the implementation.

## New Windows adaptations

[Model context](https://github.com/Drewlized/Godview/commit/831aa8a1d6d8d8767476011d9bc01b0b647c3cf6) replaces the brittle pointer prompt delimiter. The two-panel layout had changed the marker wording, allowing descriptions to be treated as the question. AskPointer passes the source question independently for context and complexity. History remains separate by provider. Adjacent identical pairs are coalesced. A long response retains both ends with an omission label instead of losing the entire exchange. No permanent notes are added.

Balanced routing can reuse a ready 27B model for a detailed utterance. Previously the route always requested 4B, so a 27B route followed by a detailed answer could require two reloads. The policy fixture checks resident, cold and ordinary cases. No real reload timing or hardware performance claim.

[Display retrieval](https://github.com/Drewlized/Godview/commit/4829047928d6b3c4e1015694f8e38aac3b4e8ff2) uses explicit Windows OCR lines and ranks whole terms, including two- and three-character terms. Neighbor lines get secondary priority. Selected rows retain source order per panel. Existing production budget is 2400 characters divided by panel count. The short-budget fixture kept GPU load and 92 percent in 57 characters out of 2150 with a 64-character cap. It tests retrieval, not model accuracy. The eight-entry image cache now removes the least recently used result at capacity and never refreshes the original three-second expiry on a hit.

Capture-enabled Windows verification passed 294 assertions including real OCR row preservation, reuse, changed pixels, pointer context separation, bounded long history and model choice. See Diagnostics/question-context.log. Full cache saturation and physical GPU switching remain open.
