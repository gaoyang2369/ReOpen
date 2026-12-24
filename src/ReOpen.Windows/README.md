# Windows adapters

Implement ReOpen.Core contracts here. Start with read-only discovery in the current user's interactive session. Resolve ownership before returning observations. Keep inaccessible paths unknown and tolerate processes that exit during capture.

Future adapters own local persistence, login integration and launches. Loading this library must never register startup, collect data or start another process.
