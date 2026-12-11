using System;

namespace SkyCD.Plugin.Sample.Menu.Exceptions;

public sealed class SampleMenuDesktopRequiredException()
    : InvalidOperationException("The sample menu command requires the desktop application.");
