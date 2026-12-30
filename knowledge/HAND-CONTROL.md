# Hand control and display layout

[GODVIEW at f85daa5](https://github.com/Drewlized/Godview/commit/f85daa5f53f157cd668d484df6a47678fceb4db1) maps the hand-control selection to a Windows display device name. A changed display layout pauses control until the user reviews the selection and restarts. The order accounts for negative origins and vertically stacked monitors.

Old index preferences are migrated against the current layout. Windows may reassign logical display names after hardware changes, so the user should confirm the intended display.

The Release build and seven isolated layout checks passed. Test actual camera tracking, display unplug/reconnect and restart on physical hardware before closing P1-04.
