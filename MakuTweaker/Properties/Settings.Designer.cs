using System;
using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace MakuTweakerNew.Properties
{
	[CompilerGenerated]
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "17.14.0.0")]
	internal sealed partial class Settings : ApplicationSettingsBase
	{

		public static Settings Default
		{
			get
			{
				return Settings.defaultInstance;
			}
		}

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("en")]
        public string lang
        {
            get
            {
                return (string)this["lang"];
            }
            set
            {
                this["lang"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("0")]
        public int langSI
        {
            get
            {
                return (int)this["langSI"];
            }
            set
            {
                this["langSI"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("True")]
        public bool firRun
        {
            get
            {
                return (bool)this["firRun"];
            }
            set
            {
                this["firRun"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("False")]
        public bool b1
        {
            get
            {
                return (bool)this["b1"];
            }
            set
            {
                this["b1"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("False")]
        public bool b2
        {
            get
            {
                return (bool)this["b2"];
            }
            set
            {
                this["b2"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("False")]
        public bool b3
        {
            get
            {
                return (bool)this["b3"];
            }
            set
            {
                this["b3"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("False")]
        public bool b4
        {
            get
            {
                return (bool)this["b4"];
            }
            set
            {
                this["b4"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("False")]
        public bool b5
        {
            get
            {
                return (bool)this["b5"];
            }
            set
            {
                this["b5"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("False")]
        public bool b6
        {
            get
            {
                return (bool)this["b6"];
            }
            set
            {
                this["b6"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("False")]
        public bool b7
        {
            get
            {
                return (bool)this["b7"];
            }
            set
            {
                this["b7"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("False")]
        public bool b8
        {
            get
            {
                return (bool)this["b8"];
            }
            set
            {
                this["b8"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("False")]
        public bool b9
        {
            get
            {
                return (bool)this["b9"];
            }
            set
            {
                this["b9"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("False")]
        public bool b10
        {
            get
            {
                return (bool)this["b10"];
            }
            set
            {
                this["b10"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("")]
        public string hiddenDrives
        {
            get
            {
                return (string)this["hiddenDrives"];
            }
            set
            {
                this["hiddenDrives"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("False")]
        public bool b11
        {
            get
            {
                return (bool)this["b11"];
            }
            set
            {
                this["b11"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("v4.3.0")]
        public string ver
        {
            get
            {
                return (string)this["ver"];
            }
            set
            {
                this["ver"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("False")]
        public bool pwsh
        {
            get
            {
                return (bool)this["pwsh"];
            }
            set
            {
                this["pwsh"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("0")]
        public int lastPage
        {
            get
            {
                return (int)this["lastPage"];
            }
            set
            {
                this["lastPage"] = value;
            }
        }

        [UserScopedSetting]
        [DebuggerNonUserCode]
        [DefaultSettingValue("False")]
        public bool satstart
        {
            get
            {
                return (bool)this["satstart"];
            }
            set
            {
                this["satstart"] = value;
            }
        }

        private static Settings defaultInstance = (Settings)SettingsBase.Synchronized(new Settings());
	}
}
