using System.Windows.Controls;

namespace SetupManager;

public partial class LicensePage : Page
{
    public LicensePage()
    {
        InitializeComponent();
        licenseText.Text = @"MYNOTES SOFTWARE LICENSE AGREEMENT

This Software License Agreement (the ""Agreement"") is entered into between you (the ""User"") and MyNotes Development Team (the ""Developer"").

1. LICENSE GRANT
The Developer grants the User a non-exclusive, non-transferable license to use the MyNotes software (the ""Software"") for personal and commercial purposes.

2. RESTRICTIONS
- The User may not reverse engineer, decompile, or disassemble the Software
- The User may not modify, adapt, or create derivative works of the Software
- The User may not distribute the Software without written permission from the Developer

3. INTELLECTUAL PROPERTY
All intellectual property rights in the Software remain with the Developer. The User acknowledges that the Software contains proprietary information.

4. WARRANTY DISCLAIMER
THE SOFTWARE IS PROVIDED ""AS IS"" WITHOUT WARRANTY OF ANY KIND, EITHER EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE.

5. LIMITATION OF LIABILITY
IN NO EVENT SHALL THE DEVELOPER BE LIABLE FOR ANY INDIRECT, INCIDENTAL, SPECIAL, OR CONSEQUENTIAL DAMAGES ARISING OUT OF THE USE OF THE SOFTWARE.

6. TERMINATION
This license is effective until terminated. The User may terminate it at any time by destroying all copies of the Software.

By accepting this agreement, you agree to be bound by the terms and conditions set forth herein.

MyNotes Development Team
Version 1.0.0";
    }
}
