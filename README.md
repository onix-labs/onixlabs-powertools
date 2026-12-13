# ONIXLabs PowerTools

Free developer tools from ONIXLabs, built with Blazor WebAssembly on the
[ONIXLabs .NET libraries](https://github.com/onix-labs/onixlabs-dotnet). Everything runs in the browser; nothing
anyone enters leaves the page.

These are the tools the old Blazor version of onixlabs.io had under `/Tools`, before the site moved to Astro, plus the
calculator, the number inspector, the HMAC, Merkle tree and JWK tools, and eight more data tables.

| Category | Tool | Path | Built on |
|---|---|---|---|
| Data tables | ASCII table: the 256 characters of code page 437, in every base, in the IBM PC's BIOS font | `/Ascii-Table` | .NET |
| Data tables | Unicode lookup: any character's name, category, UTF-8 and UTF-16 bytes and escapes, and a code point browser | `/Unicode-Lookup` | .NET |
| Data tables | HTML entities: all 2,125 named character references, with their characters and code points | `/Html-Entities` | .NET |
| Data tables | HTTP status codes: every registered code, its meaning and defining RFC | `/Http-Status-Codes` | .NET |
| Data tables | MIME types: common file extensions and their media types | `/Mime-Types` | .NET |
| Data tables | Well-known ports: common services' ports, marking the conventions | `/Well-Known-Ports` | .NET |
| Data tables | Keyboard codes: a key capture showing `event.key`, `code` and modifiers, and a reference | `/Keyboard-Codes` | .NET |
| Data tables | .NET format strings: every standard numeric and date/time format, and custom ones, applied live | `/Format-Strings` | .NET |
| Data tables | Sizes and limits: kB/KiB conversion, integer and float limits up to Int512 and Float256, powers of two | `/Sizes-And-Limits` | OnixLabs.Numerics |
| Generators | GUID generator: version 4 or 7, with hyphens, braces, quotes, commas and case as needed | `/Guid-Generator` | .NET |
| Generators | Token generator: secrets from a cryptographically secure source, with their strength in bits | `/Token-Generator` | OnixLabs.Security |
| Text encoding | Base converter: plain text, Base16, Base32, Base58 and Base64, in every alphabet the library supports | `/Base-Converter` | OnixLabs.Core |
| Cryptography | Hash generator: text or a file, with SHA-1, SHA-2 and SHA-3, including SHAKE128 and SHAKE256 at any length | `/Hash-Generator` | OnixLabs.Security.Cryptography |
| Cryptography | HMAC generator: text or a file, keyed as text, hex or Base64, with HMAC over SHA-1, SHA-2 and SHA-3 | `/Hmac-Generator` | OnixLabs.Security.Cryptography |
| Cryptography | Merkle tree: an RFC 9162 tree from lines, hex or files, with its root and inclusion and consistency proofs | `/Merkle-Tree` | OnixLabs.Security.Cryptography |
| Cryptography | JWK inspector: a public JSON Web Key or PEM key's members, RFC 7638 thumbprint, JSON and PEM | `/Jwk-Inspector` | OnixLabs.Security.Cryptography |
| Graphics | Colour picker: hex, RGB and HSL, kept in step, and copied as CSS | `/Colour-Picker` | .NET |
| Mathematics | Calculator: expressions in exact `BigDecimal`, or `Float256` and `Float128` with scientific functions | `/Calculator` | OnixLabs.Numerics |
| Mathematics | Number inspector: a number's parts, as `NumberInfo` splits it, and exactly what each .NET number type stores for it | `/Number-Inspector` | OnixLabs.Numerics |
| Mathematics | Ratio calculator: the missing term of A : B = C : D, and ratios in their simplest form | `/Ratio-Calculator` | OnixLabs.Numerics |

The ASCII table's glyphs use `Web437_IBM_BIOS.woff` from VileR's [Oldschool PC Font Pack](https://int10h.org/oldschool-pc-fonts/)
(CC BY-SA 4.0; see `wwwroot/fonts/Web437_IBM_BIOS-LICENSE.txt`), as the old site did.

Signing, key exchange and encryption tools are left out for now. In the browser, OnixLabs 17.1.0 can't create private keys or
secrets (its in-memory protection uses AES, which browser WebAssembly lacks), and ECDSA on the NIST curves, ECDH and RSA rely on
platform cryptography the browser doesn't have. That's for the library to solve first.

## Generated data

Two data sets come from Python's standard library rather than being typed in. Regenerate them when Python ships a newer Unicode or HTML
standard:

```sh
python3 scripts/generate_unicode_names.py   # wwwroot/data/unicode-names.txt, fetched by the Unicode lookup when it opens
python3 scripts/generate_html_entities.py   # Tools/Entities/html-entities.txt, built into the app
```

## Running it

```sh
dotnet run --project OnixLabs.PowerTools
dotnet test
```

The site needs the .NET 11 SDK (see `global.json`). `dotnet publish OnixLabs.PowerTools -c Release` writes a static
site to `bin/Release/net11.0/publish/wwwroot`, with a `404.html` copy of `index.html` so GitHub Pages hands deep links
to the app.

## Looking like onixlabs.io

The tools share the main site's design. `wwwroot/css/tokens.css`, `base.css` and `effects.css` are copies of
`src/styles/` in [onixlabs-website](https://github.com/onix-labs/onixlabs-website): change them there first, then copy
them here. The header and footer are ports of its `SiteHeader.astro` and `SiteFooter.astro`, and the fonts, logos and
Phosphor icons (`wwwroot/images/icons.svg`) come from the same place.

## Brochure and workbench

The home page (`Pages/Home.razor`, on `MainLayout`) is the brochure: what the tools are, a tile for each, and an advert
for the .NET libraries they're built on. Every tool opens in the workbench (`Layout/WorkbenchLayout.razor`): within the
site's content width, the categorised menu of tools on the left (`WorkbenchMenu`) and the open tool on the right. Both
use the main site's header and footer.

## Adding a tool

1. Put its logic under `OnixLabs.PowerTools/Tools/<Name>/`, with unit tests in `OnixLabs.PowerTools.UnitTests`.
2. Add a page under `Pages/` with `@layout WorkbenchLayout`, wrapped in `<ToolPage>`.
3. Add its entry to `Tools/ToolCatalogue.cs`, which lists it on the home page and in the workbench menu, under its
   `Category`. A new category also needs adding to `ToolCatalogue.Categories`. Never change a published `Path`.
