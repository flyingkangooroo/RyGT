// SPDX-FileCopyrightText: Copyright 2026 shadPS4 Emulator Project
// SPDX-License-Identifier: GPL-2.0-or-later

using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace RyGT
{
    /// FEAT-GT7-1222: GT7's switch for objects that something else hides, with a headset and without one.
    static class HiddenObjects
    {
        public const string WetRoad = "SHADGT_GT7_SKIP_HIDDEN_WET";
        /// On unless it is set to 0.
        public static bool Read(IEnumerable<EnvVar> env, string name) { return VrDetail.Read(env, name, 1) != 0; }
        /// FEAT-GT7-1291: 1 leaves the player's own driver or steering wheel out (FEAT-GT7-1290, GT7 1.73), with a headset and without one.
        public const string Driver = "SHADGT_GT7_HIDE_DRIVER", Wheel = "SHADGT_GT7_HIDE_WHEEL";
        public static bool ReadCockpit(IEnumerable<EnvVar> env, string name) { return VrDetail.Read(env, name, 0) == 1; }
    }

    partial class LoaderForm
    {
        void BuildHiddenObjects(TableLayoutPanel graphicsPage)
        {
            var cockpit = Section(graphicsPage, "Cockpit");
            var driver = new ToggleRow { Name = HiddenObjects.Driver, Text = "Hide driver", NoLine = true, AccessibleName = "Hide driver" };
            cockpit.Controls.Add(driver);
            var wheel = new ToggleRow { Name = HiddenObjects.Wheel, Text = "Hide steering wheel", NoLine = true, AccessibleName = "Hide steering wheel" };
            cockpit.Controls.Add(wheel);
            cockpit.Controls.Add(Hint("Leaves out the driver's body and hands, or the steering wheel, in your own car, on the monitor and in VR. The other cars keep theirs. Also gone when you see your car from outside. Needs GT7 1.73. Takes effect when the game starts."));
            var card = Section(graphicsPage, "Hidden objects");
            var wet = new ToggleRow { Text = "Skip hidden objects in wet road reflections", NoLine = true, AccessibleName = "Skip hidden objects in wet road reflections" };
            card.Controls.Add(wet);
            card.Controls.Add(Hint("Leaves out objects that are fully behind something else in what a wet road mirrors, which gives the processor less to do. An object that comes into view may show up in the reflection a moment later. Takes effect when the game starts."));
            bool reading = false;
            Action read = delegate
            {
                reading = true;
                try
                {
                    var env = SettingsOf(GameKind.GT7).Env;
                    wet.Checked = HiddenObjects.Read(env, HiddenObjects.WetRoad);
                    driver.Checked = HiddenObjects.ReadCockpit(env, HiddenObjects.Driver);
                    wheel.Checked = HiddenObjects.ReadCockpit(env, HiddenObjects.Wheel);
                }
                finally { reading = false; }
            };
            Action<string, bool> write = delegate (string name, bool on)
            {
                if (reading) return;
                var s = SettingsOf(GameKind.GT7);
                VrDetail.Write(s.Env, name, on ? "1" : "0");
                try { s.Save(); }
                catch (Exception e) { MessageBox.Show(this, "Could not save the setting: " + e.Message); }
            };
            read();
            graphicsPage.VisibleChanged += delegate { if (graphicsPage.Visible) read(); }; // the Advanced page may have changed them
            wet.CheckedChanged += delegate { write(HiddenObjects.WetRoad, wet.Checked); };
            driver.CheckedChanged += delegate { write(HiddenObjects.Driver, driver.Checked); };
            wheel.CheckedChanged += delegate { write(HiddenObjects.Wheel, wheel.Checked); };
        }
    }
}
