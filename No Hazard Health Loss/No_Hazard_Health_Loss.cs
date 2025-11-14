using Modding;
using System;
using System.Collections.Generic;

namespace No_Hazard_Health_Loss
{
    public class No_Hazard_Health_LossMod : Mod, IMenuMod
    {
        private static No_Hazard_Health_LossMod? _instance;
        private bool enabled = true;

        internal static No_Hazard_Health_LossMod Instance
        {
            get
            {
                if (_instance == null)
                {
                    throw new InvalidOperationException($"An instance of {nameof(No_Hazard_Health_LossMod)} was never constructed");
                }
                return _instance;
            }
        }

        public bool ToggleButtonInsideMenu => throw new NotImplementedException();

        public override string GetVersion() => GetType().Assembly.GetName().Version.ToString();

        public No_Hazard_Health_LossMod() : base("No_Hazard_Health_Loss")
        {
            _instance = this;
        }

        public override void Initialize()
        {
            Log("Initializing");

            ModHooks.AfterTakeDamageHook += DamageValuePatcher;
        }

        private int DamageValuePatcher(int hazardType, int damageAmount)
        {
            if(hazardType >=2 && hazardType <= 5 && this.enabled)
            {
                return 0;
            }
            return damageAmount;
        }

        public List<IMenuMod.MenuEntry> GetMenuData(IMenuMod.MenuEntry? toggleButtonEntry)
        {
            return new List<IMenuMod.MenuEntry>
            {
                new IMenuMod.MenuEntry
                {
                    Name="Hazard Damage Invulnerability",
                    Values = new string[]{"On", "Off"},
                    Saver = opt => this.enabled = opt ==0,
                    Loader = () => this.enabled == true ? 0: 1
                }
            };
        }
    }
}
