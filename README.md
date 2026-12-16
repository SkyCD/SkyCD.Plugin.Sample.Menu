[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.Sample.Menu?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.Sample.Menu?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Sample.Menu/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.Sample.Menu/plugin-tests.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Sample.Menu/actions/workflows/plugin-tests.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.Sample.Menu/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.Sample.Menu/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Sample Menu

This is a sample plugin for developers who want to see how a SkyCD plugin adds its own
command to the application menu. A plugin is an add-on package that extends SkyCD without
modifying the main program, and this one does the smallest useful thing: it puts an
"Example" entry under the **Tools** menu, and clicking it opens a small window with a
message. Read the source and you get a working template for menu contributions, a dialog,
translations, and error handling in your own plugin.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Sample Menu" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download `SkyCD.Plugin.Sample.Menu.1.0.4.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.Sample.Menu/releases).
2. Rename the file to end with `.zip`, extract it, and copy the contents into a new folder
   under your SkyCD plugin folder (set under **Options → Plugins → Plugin folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

## Quick start

1. Install the plugin as described above.
2. Open the **Tools** menu in the SkyCD main window. Below the built-in entries you will
   find a separator and a new entry called **Example**.
3. Click **Example**. A small window opens with the message "did you thought that this
   sample plugin can do something useful? 😉". Click **OK** to close it.

If the command runs outside the desktop application (which the sample guards against), you
get a translatable error message instead of a crash. The plugin ships English and Lithuanian
translations as example material for your own plugins.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.Sample.Menu/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: install the current .NET SDK. This repository builds against the
  published SkyCD.SDK package, which defines the plugin contracts; no local SkyCD checkout
  is needed. Restore requires access to the SkyCD GitHub Packages feed.
- Build and test:
  `dotnet build src/SkyCD.Plugin.Sample.Menu/SkyCD.Plugin.Sample.Menu.csproj -c Release` and
  `dotnet test tests/SkyCD.Plugin.Sample.Menu.Tests/SkyCD.Plugin.Sample.Menu.Tests.csproj -c Release`.

Licensed under BSD-2-Clause. See LICENSE.