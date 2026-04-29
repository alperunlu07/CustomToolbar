using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityToolbarExtender;
using UnityEditor;

[Serializable]
internal class ToolbarEnterPlayMode : BaseToolbarElement {
#if UNITY_2019_3_OR_NEWER
	[SerializeField] int selectedEnterPlayMode;
	string[] enterPlayModeOption;
#endif

	public override string NameInList => "[Dropdown] Enter play mode option";
	public override int SortingGroup => 2;

	public override void Init() {
		enterPlayModeOption = new[]{
			"Disabled",
			"Reload All",
			"Reload Scene",
			"Reload Domain",
			"FastMode",
		};
#if UNITY_2019_3_OR_NEWER
		ApplyToEditorSettings();
#endif
	}

	protected override void OnDrawInList(Rect position) {

	}

	protected override void OnDrawInToolbar() {
#if UNITY_2019_3_OR_NEWER
		if (enterPlayModeOption == null)
			Init();

		EditorGUI.BeginChangeCheck();
		int newSelection = EditorGUILayout.Popup(selectedEnterPlayMode, enterPlayModeOption, GUILayout.Width(WidthInToolbar));
		if (EditorGUI.EndChangeCheck() && 0 <= newSelection && newSelection < enterPlayModeOption.Length) {
			selectedEnterPlayMode = newSelection;
			ApplyToEditorSettings();
#if UNITY_2020_3_OR_NEWER
			CustomToolbarSetting.instance.Save();
#endif
		}
#endif
	}

#if UNITY_2019_3_OR_NEWER
	void ApplyToEditorSettings() {
		EditorSettings.enterPlayModeOptionsEnabled = selectedEnterPlayMode != 0;
		if (selectedEnterPlayMode > 0)
			EditorSettings.enterPlayModeOptions = (EnterPlayModeOptions)(selectedEnterPlayMode - 1);
	}
#endif
}
