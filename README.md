
Chromedriver.exe file download and placement
=================================

Purpose
-------
Short instructions to obtain the latest Chromedriver matching the Chrome browser on your machine, and where to place it so tests find it at runtime.



Where to place chromedriver
---------------------------
- Place chromedriver.exe next to the test assembly output so AppContext.BaseDirectory (or AppDomain.CurrentDomain.BaseDirectory) can find it. Typical path for Debug build: bin\Debug\net10.0\chromedriver.exe
- Or put it on PATH or use the driver manager to provide an executable path when creating the driver.

Notes
-----
- Always match the chromedriver major version to the installed Chrome major version.
  
- If you prefer automatic handling, use Selenium Manager or WebDriverManager to avoid manual steps. But unfortunately  the URLs that WebDriverManager uses to download an updated driver have changed, but the NuGet package has not been updated to use the new URLs. it appears the auto-update feature of WebDriverManager.Net is broken because Google and Microsoft have changed the URLs used to download the zip files containing web driver executables.

References
----------
- https://chromedriver.chromium.org/
- https://chromedriver.storage.googleapis.com/
- Selenium Manager / Selenium docs
