using System;
using UnityEngine;

namespace LimitlessDev.RetroLookPro
{
	[Serializable]
	public class Preset
	{
		[Header("Bottom Noise")]
		public Texture2D _BottomNoiseTexture;

		public bool useBottomNoise = true;

		[Range(0f, 0.5f)]
		public float bottomHeight = 0.04f;

		[Range(0f, 3f)]
		public float bottomIntensity = 1f;

		public bool useBottomStretch = true;

		[HideInInspector]
		public Material _bottomNoiseMat;

		[Space]
		public ResolutionMode resolutionMode;

		public int resolutionModeIndex;

		public Vector2Int resolution;

		public int pixelSize;

		public float dither;

		public float opacity;

		public int colorPresetIndex;

		public bool f_show_colorPalette;

		public bool enableColorPalette;

		[Header("TV Mode")]
		public bool _enableTVmode;

		[HideInInspector]
		public Material _VHS_Material;

		public Texture _VHSNoise;

		public float _textureIntensity = 0.713f;

		public float _VerticalOffsetFrequency;

		public float _verticalOffset = 0.076f;

		public float _offsetColor = 0.0108f;

		public float _OffsetDistortion = 1210f;

		public bool _scan;

		public float _adjustLines = 2f;

		public Color _scanLinesColor;

		[HideInInspector]
		public Material _TV_Material;

		public float _hardScan;

		public float _resolution;

		public float maskDark = 0.5f;

		public float maskLight = 1.5f;

		public Vector4 warp;

		[Space]
		[HideInInspector]
		public Shader sh_first;

		[HideInInspector]
		public Shader sh_second;

		[HideInInspector]
		public Shader sh_third;

		[HideInInspector]
		public Shader sh_fourth;

		[HideInInspector]
		public Shader sh_clear;

		[HideInInspector]
		public Shader sh_tape;

		[HideInInspector]
		public Material m_1;

		[HideInInspector]
		public Material m_2;

		[HideInInspector]
		public Material m_3;

		[HideInInspector]
		public Material m_4;

		[HideInInspector]
		public Material m_clear;

		[HideInInspector]
		public Material m_tape_noise;

		[Header("ByPass mode")]
		public bool enableCustomTexture;

		public Texture bypassTex;

		public Sprite spriteTex;

		[Space]
		[HideInInspector]
		public bool f_show_Bleed;

		[HideInInspector]
		public bool f_show_Fisheye;

		[HideInInspector]
		public bool f_show_Vignette;

		[HideInInspector]
		public bool f_show_Noise;

		[HideInInspector]
		public bool f_show_Jitter;

		[HideInInspector]
		public bool f_show_Signal;

		[HideInInspector]
		public bool f_show_Artefacts;

		[HideInInspector]
		public bool f_show_Extra;

		[HideInInspector]
		public bool f_show_Bypass;

		[HideInInspector]
		public bool f_show_TV_mode;

		[HideInInspector]
		public bool f_show_Old_TV_mode;

		[HideInInspector]
		public bool f_show_Bottom_Noise_mode;

		[HideInInspector]
		public bool f_show_Glitch_Effects;

		[Header("Old Film effect")]
		public bool o_Enable_negative_props;

		public bool o_Enable_Old_TV_effects;

		public float o_Luminosity = 0.2f;

		public float o_Negative;

		public float o_Vignette = 1f;

		public float o_FPS = 12f;

		public float o_contrast = 1f;

		public float o_burn;

		public float o_sceneCut = 0.5f;

		public float o_Fade = 1f;

		public Material o_negative_mat;

		public Material o_oldfilm_mat;

		[Header("Bleed effect")]
		public int b_Mode;

		public bool b_Bleed = true;

		public int b_LinesMode;

		public float b_ScreenLinesNum = 240f;

		public float b_BleedAmount = 1f;

		public bool b_BleedDebug;

		public int b_BleedLength = 21;

		public bool b_BleedCurveEditMode;

		public bool b_BleedCurveSync;

		public AnimationCurve b_BleedCurve1 = AnimationCurve.Linear(0f, 1f, 1f, 0f);

		public AnimationCurve b_BleedCurve2 = AnimationCurve.Linear(0f, 0.5f, 1f, 0f);

		public AnimationCurve b_BleedCurve3 = AnimationCurve.Linear(0f, 0.5f, 1f, 0f);

		[Space]
		[Header("Glitch Effect")]
		public bool g_enable_glitch;

		public float g_strength = 1f;

		public float g_fade = 1f;

		public float g_speed = 1f;

		public Material g_GlitchMat1;

		[Header("Glitch Effect2")]
		public bool g_enable_glitch2;

		public float g_2Intensity = 1f;

		public float g_2Res;

		public float g_2speed;

		public Material g_GlitchMat2;

		[Header("Fisheye Effect")]
		public bool f_Fisheye = true;

		public float f_FisheyeBend = 1f;

		public int f_FisheyeType;

		public float f_FisheyeSize = 1.5f;

		public float f_CutoffX = 1f;

		public float f_CutoffY = 1f;

		public float f_FadeX = 20f;

		public float f_FadeY = 20f;

		[Space]
		[Header("Vignette Effect")]
		public bool v_Vignette;

		public float v_VignetteAmount = 1f;

		public float v_VignetteSpeed = 1f;

		[Space]
		[Header("Noise")]
		public bool n_enableNoise;

		public int n_NoiseMode = 1;

		public float n_NoiseLinesAmountY = 220f;

		public float n_NoiseSignalProcessing = 0.1f;

		public bool f_Granularity;

		public float f_GranularityAmount = 0.09f;

		[Header("Signal Noise")]
		public bool f_SignalNoise = true;

		public float f_SignalNoiseAmount = 0.2f;

		public float f_SignalNoisePower = 0.68f;

		[Header("Tape Noise")]
		public bool f_TapeNoise = true;

		public float f_TapeNoiseTH = 0.68f;

		public float f_TapeNoiseAmount = 1f;

		public float f_TapeNoiseSpeed = 1f;

		[Header("Line Noise")]
		public bool f_LineNoise = true;

		public float f_LineNoiseAmount = 1f;

		public float f_LineNoiseSpeed = 3f;

		[Space]
		[Header("Video Shake filter")]
		public bool j_enableJitter;

		public bool j_ScanLines;

		public float j_ScanLinesWidth = 15f;

		public bool j_LinesFloat;

		public float j_LinesSpeed = 1f;

		public bool j_Stretch = true;

		public bool j_JitterHorizontal = true;

		public float j_JitterHorizAmount = 0.2f;

		public bool j_JitterVertical;

		public float j_VertAmount = 1f;

		public float j_VertSpeed = 1f;

		public bool j_TwitchHorizontal;

		public float j_TwitchHorizFreq = 1f;

		public bool j_TwitchVertical;

		public float j_TwitchVertFreq = 1f;

		[Space]
		[Header("Picture correction")]
		public bool p_PictureCorrection;

		public float p_PictureCorr1;

		public float p_PictureCorr2;

		public float p_PictureCorr3;

		public float p_PictureShift1 = 1f;

		public float p_PictureShift2 = 1f;

		public float p_PictureShift3 = 1f;

		public float p_Gamma = 1f;

		[Header("Artefacts")]
		public bool a_Artefacts;

		public int a_ArtefactsMode;

		public float a_ArtefactsThreshold = 0.1f;

		public float a_ArtefactsAmount = 2f;

		public float a_ArtefactsFadeAmount = 0.82f;

		public Color a_ArtefactsColor = new Color(1f, 0.8f, 0.2f);

		public bool a_ArtefactsDebug;

		[Space]
		public bool independentTimeOn;

		public Preset ShallowCopy()
		{
			return (Preset)MemberwiseClone();
		}
	}
}
