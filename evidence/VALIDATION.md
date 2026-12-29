# Knowledge validation · 2026-12-29

Run from a knowledge checkout with Python 3.9+ using standard library only.

~~~sh
python tools/lookup.py "Failed to reset the whisper model loader"
python tools/lookup.py "slow native scrolling" --limit 2
python tools/check.py
python tools/check.py --archive
~~~

The first 37 routing examples exposed ambiguous PR 20 and VRAM ownership. A second batch initially returned the intended first result for 12 of 14 natural-language queries. Added aliases for speaker silence and slow scrolling in Chrome. After correction, 51/51 fixed regression cases returned the expected first ID, median 90 characters per first result. This measures the maintained examples, not general recall, tokens or billing. The default lookup reads only routing metadata. For ambiguous requests include a filename or method and allow multiple results.

The staged check covered 14 current entries, 285 pages, 1,144 labeled destinations with 878 distinct URLs, and original SHA-256 and display paths for all 25 uploads. It checks file targets, dates, duplicate keys, index membership, status consistency and source pin shape. The extended check compares page URLs with PDF annotation records. It does not validate every external server, anchor, semantic contradiction, vendor claim, historical artifact or worker permission. Recheck upstream references and source applicability when changing an entry. Preserve original URL and mark a broken destination before adding a replacement.

No automatic schedule. Run the quick check on each maintenance change and the extended check on archive changes. Evidence labels apply only to the scope in the entry. VERIFIED IN GODVIEW means inspected implementation or scoped application test. EXPERIMENTALLY TESTED indicates a fixture or candidate. PROPOSED is an unaccepted recommendation. UNVERIFIED indicates unresolved evidence. Move obsolete choices out of active routing, preserving the older commit and linking its replacement.
