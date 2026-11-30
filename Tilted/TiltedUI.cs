using Dalamud.Interface.Windowing;
using Dalamud.Bindings.ImGui;
using System;
using System.Numerics;

namespace Tilted
{
  public class TiltedUI : Window, IDisposable
  {
    private readonly ConfigurationMKII configuration;

    public TiltedUI(ConfigurationMKII configuration)
      : base(
        Loc.T("Tilted##ConfigWindow"),
        ImGuiWindowFlags.AlwaysAutoResize
        | ImGuiWindowFlags.NoResize
        | ImGuiWindowFlags.NoCollapse
      )
    {
      this.configuration = configuration;

      SizeConstraints = new WindowSizeConstraints()
      {
        MinimumSize = new Vector2(468, 0),
        MaximumSize = new Vector2(468, 1000)
      };
    }

    public void Dispose()
    {
      GC.SuppressFinalize(this);
    }

    public override void OnClose()
    {
      base.OnClose();
      configuration.IsVisible = false;
      configuration.Save();
    }

    private void DrawSectionMasterEnable()
    {
      // can't ref a property, so use a local copy
      var enabled = configuration.MasterEnable;
      if (ImGui.Checkbox(Loc.T("Master Enable"), ref enabled))
      {
        configuration.MasterEnable = enabled;
        configuration.Save();
      }
      var enabledInGpose = configuration.EnableInGpose;
      if (ImGui.Checkbox(Loc.T("Enable in Gpose"), ref enabledInGpose))
      {
        configuration.EnableInGpose = enabledInGpose;
        configuration.Save();
      }
    }

    private void DrawCheckbox(string label, string key, Func<bool> getter, Action<bool> setter)
    {
      ImGui.TextWrapped(label);
      var value = getter();
      if (ImGui.Checkbox(key, ref value))
      {
        setter(value);
      }
    }

    private void DrawTriggersSection()
    {
      if (ImGui.CollapsingHeader(Loc.T("Triggers")))
      {
        ImGui.Indent();

        if (ImGui.CollapsingHeader(Loc.T("Duties")))
        {
          ImGui.Indent();
          DrawCheckbox(
            Loc.T("Enables when entering a Duty such as Dungeons and Trials.\nDisables after leaving the Duty."),
            Loc.T("Trigger##EnabledInDuties"),
            () => configuration.EnableInDuty,
            (value) =>
            {
              configuration.EnableInDuty = value;
              configuration.Save();
            }
          );
          ImGui.Unindent();
        }

        if (ImGui.CollapsingHeader(Loc.T("Combat")))
        {
          ImGui.Indent();
          DrawCheckbox(
            Loc.T("Enables when entering combat.\nWaits \"Timeout\" seconds after leaving combat before disabling.\nClick \"Set\" to copy Auto-sheathe timer."),
            Loc.T("Trigger##EnabledInCombat"),
            () => configuration.EnableInCombat,
            (value) =>
            {
              configuration.EnableInCombat = value;
              configuration.Save();
            }
          );

          var combatTimeout = configuration.CombatTimeoutSeconds;
          if (ImGui.Button(Loc.T("Set##SetCombatTimeout")))
          {
            combatTimeout = TiltedHelper.GetWeaponAutoPutAwayTime();
          }
          ImGui.SameLine();
          if (ImGui.InputFloat(Loc.T("Timeout##CombatTmeout"), ref combatTimeout, 0.1f, 1.0f))
          {
            combatTimeout = Math.Clamp(combatTimeout, 0f, 10f);
            configuration.CombatTimeoutSeconds = combatTimeout;
            configuration.Save();
          }
          ImGui.Unindent();
        }

        if (ImGui.CollapsingHeader(Loc.T("Weapon Sheathed")))
        {
          ImGui.Indent();
          DrawCheckbox(
            Loc.T("Enables when un-sheathing weapons.\nDisables when sheathing weapons."),
            Loc.T("Trigger##EnabledUnsheathed"),
            () => configuration.EnableUnsheathed,
            (value) =>
            {
              configuration.EnableUnsheathed = value;
              configuration.Save();
            }
          );
          ImGui.Unindent();
        }

        if (ImGui.CollapsingHeader(Loc.T("Mounted")))
        {
          ImGui.Indent();
          DrawCheckbox(
            Loc.T("Enables when riding a Mount.\nDisables when dismounting."),
            Loc.T("Trigger##EnabledWhileMounted"),
            () => configuration.EnableMounted,
            (value) =>
            {
              configuration.EnableMounted = value;
              configuration.Save();
            }
          );
          ImGui.Unindent();
        }

        if (ImGui.CollapsingHeader(Loc.T("Flying")))
        {
          ImGui.Indent();
          DrawCheckbox(
            Loc.T("Enables when flying on a Mount.\nDisables when landed."),
            Loc.T("Trigger##EnabledWhileFlying"),
            () => configuration.EnableFlying,
            (value) =>
            {
              configuration.EnableFlying = value;
              configuration.Save();
            }
          );
          ImGui.Unindent();
        }

        if (ImGui.CollapsingHeader(Loc.T("Zoomed")))
        {
          ImGui.Indent();
          DrawCheckbox(
            Loc.T("Enables when zooming in past certain amount.\nDisables when zooming out."),
            Loc.T("Trigger##EnabledZoomed"),
            () => configuration.EnableZoomed,
            (value) =>
            {
              configuration.EnableZoomed = value;
              configuration.Save();
            }
          );

          var triggerDistance = configuration.ZoomedTriggerDistance;
          if (ImGui.Button(Loc.T("Set##TriggerDistance")))
          {
            triggerDistance = TiltedHelper.GetActiveCameraDistance();
          }
          ImGui.SameLine();
          if (ImGui.InputFloat(Loc.T("Enabled##TriggerDistance"), ref triggerDistance, 0.1f, 1.0f))
          {
            triggerDistance = Math.Clamp(triggerDistance, 1.5f, 20f);
          }

          if (triggerDistance != configuration.ZoomedTriggerDistance)
          {
            configuration.ZoomedTriggerDistance = triggerDistance;
            configuration.Save();
          }

          ImGui.Unindent();
        }

        ImGui.Unindent();
      }
    }

    private void DrawTweaksSection()
    {
      if (ImGui.CollapsingHeader(Loc.T("Tweaks")))
      {
        ImGui.Indent();

        DrawTiltAngleSection();
        DrawCameraDistanceSection();

        ImGui.Unindent();
      }
    }

    private void DrawTiltAngleSection()
    {
      if (ImGui.CollapsingHeader(Loc.T("Tilt Angle")))
      {
        ImGui.Indent();

        ImGui.TextWrapped(Loc.T("These values alter the Character Configuration value:\n  \"3rd Person Camera Angle\".\nClick \"Set\" to copy the current camera tilt angle"));

        var tiltEnabled = configuration.EnableTweakingCameraTilt;
        if (ImGui.Checkbox(Loc.T("Enabled##TweakCameraTilt"), ref tiltEnabled))
        {
          configuration.EnableTweakingCameraTilt = tiltEnabled;
          configuration.Save();
        }

        int inTilt = (int)configuration.CameraTiltWhenEnabled;
        if (ImGui.Button(Loc.T("Set##InTilt")))
        {
          inTilt = (int)TiltedHelper.GetTiltOffset();
        }
        ImGui.SameLine();
        if (ImGui.InputInt(Loc.T("Enabled##EnabledTilt"), ref inTilt))
        {
          inTilt = Math.Clamp(inTilt, 0, 100);
        }

        if (inTilt != configuration.CameraTiltWhenEnabled)
        {
          configuration.CameraTiltWhenEnabled = (uint)inTilt;
          configuration.Save();
        }

        int outTilt = (int)configuration.CameraTiltWhenDisabled;
        if (ImGui.Button(Loc.T("Set##OutTilt")))
        {
          outTilt = (int)TiltedHelper.GetTiltOffset();
        }
        ImGui.SameLine();
        if (ImGui.InputInt(Loc.T("Disabled##DisabledTilt"), ref outTilt))
        {
          outTilt = Math.Clamp(outTilt, 0, 100);
        }

        if (outTilt != configuration.CameraTiltWhenDisabled)
        {
          configuration.CameraTiltWhenDisabled = (uint)outTilt;
          configuration.Save();
        }

        var smoothing = configuration.EnableCameraTiltSmoothing;
        if (ImGui.Checkbox(Loc.T("Smoothing##SmoothingTilt"), ref smoothing))
        {
          configuration.EnableCameraTiltSmoothing = smoothing;
          configuration.Save();
        }

        var mapping = configuration.EnableDistanceToTiltMapping;
        if (ImGui.Checkbox(Loc.T("Interpolate by Distance##MappingTilt"), ref mapping))
        {
          configuration.EnableDistanceToTiltMapping = mapping;
          configuration.Save();
        }

        float maximumDistance = configuration.MaximumCameraDistance;
        if (ImGui.Button(Loc.T("Set##MaximumDistance")))
        {
          maximumDistance = TiltedHelper.GetActiveCameraDistance();
          configuration.MaximumCameraDistance = maximumDistance;
          configuration.Save();
        }
        ImGui.SameLine();
        if (ImGui.InputFloat(Loc.T("Maximum##MaximumDistance"), ref maximumDistance))
        {
          maximumDistance = Math.Clamp(maximumDistance, 1.5f, 20.0f);
          configuration.MaximumCameraDistance = maximumDistance;
          configuration.Save();
        }

        float minimumDistance = configuration.MinimumCameraDistance;
        if (ImGui.Button(Loc.T("Set##MinimumDistance")))
        {
          minimumDistance = TiltedHelper.GetActiveCameraDistance();
          configuration.MinimumCameraDistance = minimumDistance;
          configuration.Save();
        }
        ImGui.SameLine();
        if (ImGui.InputFloat(Loc.T("Minimum##MinimumDistance"), ref minimumDistance))
        {
          minimumDistance = Math.Clamp(minimumDistance, 1.5f, 20.0f);
          configuration.MinimumCameraDistance = minimumDistance;
          configuration.Save();
        }

        ImGui.Indent();
        ImGui.TextWrapped(Loc.T("When this setting is enabled the Camera Tilt will be set to a value in-between the \"Enabled\" and \"Disabled\" values based on the camera's distance from your character.")
          + Loc.T("\nTriggers and Smoothing will have no effect while this setting is enabled.")
          );
        ImGui.Unindent();

        ImGui.Unindent();
      }
    }

    private void DrawCameraDistanceSection()
    {
      if (ImGui.CollapsingHeader(Loc.T("Camera Distance")))
      {
        ImGui.Indent();

        ImGui.TextWrapped(Loc.T("Tweaks the camera distance (Zoom).")
          + Loc.T("\nOnly happens when transitioning between states")
          + Loc.T("\nSmoothing is always applied.")
          + Loc.T("\nClick \"Set\" to copy the current camera distance.")
          + Loc.T("\n(Disabled when using Zoomed trigger."));

        var distanceEnabled = configuration.EnableCameraDistanceTweaking;
        if (ImGui.Checkbox(Loc.T("Enabled##TweakCameraDistance"), ref distanceEnabled))
        {
          configuration.EnableCameraDistanceTweaking = distanceEnabled;
          configuration.Save();
        }

        var inDistance = configuration.CameraDistanceWhenEnabled;
        if (ImGui.Button(Loc.T("Set##InDistance")))
        {
          inDistance = TiltedHelper.GetActiveCameraDistance();
        }
        ImGui.SameLine();
        if (ImGui.InputFloat(Loc.T("Enabled##EnabledDistance"), ref inDistance, 0.1f, 1.0f))
        {
          inDistance = Math.Clamp(inDistance, 1.5f, 20f);
        }

        if (inDistance != configuration.CameraDistanceWhenEnabled)
        {
          configuration.CameraDistanceWhenEnabled = inDistance;
          configuration.Save();
        }

        var outDistance = configuration.CameraDistanceWhenDisabled;
        if (ImGui.Button(Loc.T("Set##OutDistance")))
        {
          outDistance = TiltedHelper.GetActiveCameraDistance();
        }
        ImGui.SameLine();
        if (ImGui.InputFloat(Loc.T("Disabled##DisabledDistance"), ref outDistance, 0.1f, 1.0f))
        {
          outDistance = Math.Clamp(outDistance, 1.5f, 20f);
        }

        if (outDistance != configuration.CameraDistanceWhenDisabled)
        {
          configuration.CameraDistanceWhenDisabled = outDistance;
          configuration.Save();
        }
        ImGui.Unindent();
      }
    }

    public void DrawDebugSection()
    {
      if (ImGui.CollapsingHeader(Loc.T("Debug Options")))
      {
        ImGui.Indent();

        ImGui.TextWrapped(Loc.T("Debug Options\nUse these to test your settings."));
        var forceEnabled = configuration.DebugForceEnabled;
        if (ImGui.Checkbox(Loc.T("Force Enabled"), ref forceEnabled))
        {
          configuration.DebugForceEnabled = forceEnabled;
          configuration.Save();
        }

        ImGui.Unindent();
      }
    }

    public override void Draw()
    {
      DrawSectionMasterEnable();

      ImGui.Separator();

      DrawTriggersSection();

      ImGui.Separator();

      DrawTweaksSection();

      ImGui.Separator();

      DrawDebugSection();
    }
  }
}
