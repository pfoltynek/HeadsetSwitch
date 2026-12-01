# Third-party notices

HeadsetSwitch itself is licensed under the MIT License (see LICENSE). The self-contained release build also ships
the components listed below. The listed components are licensed under the MIT License; the .NET runtime and the
Velopack native binaries also contain third-party code under other licenses (see below).

## Velopack 1.2.161

Installer and update framework (https://github.com/velopack/velopack). License: MIT. No other NuGet packages are
shipped with it for this target.

Copyright © 2021 Caelan Sayler
Copyright © 2024 Velopack Ltd.

MIT License

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

## Velopack native binaries (Update.exe, Setup) 1.2.161

The installer (Setup.exe) and the update/launch stubs (Update.exe and the launcher stub) that `vpk pack` places in the
installation folder are native Rust programs from the same Velopack release. License: MIT, same terms and copyright
as the Velopack section above (https://github.com/velopack/velopack/blob/1.2.161/LICENSE).

They are statically linked with 225 open-source Rust crates (MIT, Unicode-3.0, ISC, Apache-2.0, BSD-3-Clause,
CDLA-Permissive-2.0, Zlib; no copyleft). Their license texts and the list of crates are reproduced in full in the
"Notices for the Velopack native binaries" section after this document (file THIRD-PARTY-NOTICES-VELOPACK.txt in the
repository). The crate versions are those pinned in https://github.com/velopack/velopack/blob/1.2.161/Cargo.lock.

## .NET Runtime 11.0.0

The .NET runtime and base class libraries (https://github.com/dotnet/runtime), bundled self-contained in the
single-file executable. License: MIT.

Copyright (c) .NET Foundation and Contributors

MIT License

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.

The runtime itself contains third-party code under other licenses. Its own notices are reproduced in full in the
"Notices for the .NET runtime" section after this document (file THIRD-PARTY-NOTICES-DOTNET.txt in the repository).

## Windows Forms 11.0.0

Windows Forms (https://github.com/dotnet/winforms), part of Microsoft.WindowsDesktop.App, bundled self-contained.
License: MIT.

Copyright (c) .NET Foundation and Contributors

MIT License

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
