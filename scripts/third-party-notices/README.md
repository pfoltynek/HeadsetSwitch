# Regenerating THIRD-PARTY-NOTICES-VELOPACK.txt

The file lists the Rust crates statically linked into Velopack's native `Update.exe`, `Setup.exe` and launcher stub
(shipped by `vpk pack`). Redo it whenever the Velopack package / `vpk` tool version is bumped.

Prerequisites: Rust (MSVC toolchain) and `cargo install cargo-about --locked --features cli`. On a machine whose
Visual Studio lacks the x64 C++ libraries, run the commands from a `vcvars64.bat` environment (e.g. VS Build Tools:
`...\BuildTools\VC\Auxiliary\Build\vcvars64.bat`), otherwise linking fails with `LNK1104: msvcrt.lib`.

```
git clone --depth 1 --branch <tag> https://github.com/velopack/velopack velopack-src   # tag == Velopack version, e.g. 1.2.161
cd velopack-src
cargo about generate -c <repo>/scripts/third-party-notices/about.toml -m src/bins/Cargo.toml --features windows --locked <repo>/scripts/third-party-notices/about.hbs -o notices.txt
```

(On Windows the clone may report "Filename too long" for test fixtures; that is harmless.)

Then replace everything below the header in `THIRD-PARTY-NOTICES-VELOPACK.txt` with `notices.txt` (keep the header,
updating the version, tag and crate count), and update the version in `THIRD-PARTY-NOTICES.md`.

Cross-check the crate list with `cargo tree -e normal --target x86_64-pc-windows-msvc -p velopack_bins --features windows`
(the arm64 target adds `windows_aarch64_msvc`). `about.toml` accepts only permissive licenses plus MPL-2.0; if
generation fails on a new license, review it before accepting it (nothing copyleft should be shipped unnoticed).
The template uses triple braces so that handlebars does not HTML-escape the license texts.
