using System;
using UnityEngine;

namespace UnityStandardAssets.CinematicEffects
{
	[ExecuteInEditMode]
	[RequireComponent(typeof(Camera))]
	[AddComponentMenu("Image Effects/Cinematic/Tonemapping and Color Grading")]
	[ImageEffectAllowedInSceneView]
	public class TonemappingColorGrading : MonoBehaviour
	{
		[AttributeUsage(AttributeTargets.Field)]
		public class SettingsGroup : Attribute
		{
		}

		public class IndentedGroup : PropertyAttribute
		{
		}

		public class ChannelMixer : PropertyAttribute
		{
		}

		public class ColorWheelGroup : PropertyAttribute
		{
			public int minSizePerWheel = 60;

			public int maxSizePerWheel = 150;

			public ColorWheelGroup()
			{
			}

			public ColorWheelGroup(int minSizePerWheel, int maxSizePerWheel)
			{
				this.minSizePerWheel = minSizePerWheel;
				this.maxSizePerWheel = maxSizePerWheel;
			}
		}

		public class Curve : PropertyAttribute
		{
			public Color color = Color.white;

			public Curve()
			{
			}

			public Curve(float r, float g, float b, float a)
			{
				color = new Color(r, g, b, a);
			}
		}

		[Serializable]
		public struct EyeAdaptationSettings
		{
			public bool enabled;

			[Min(0f)]
			[Tooltip("Midpoint Adjustment.")]
			public float middleGrey;

			[Tooltip("The lowest possible exposure value; adjust this value to modify the brightest areas of your level.")]
			public float min;

			[Tooltip("The highest possible exposure value; adjust this value to modify the darkest areas of your level.")]
			public float max;

			[Min(0f)]
			[Tooltip("Speed of linear adaptation. Higher is faster.")]
			public float speed;

			[Tooltip("Displays a luminosity helper in the GameView.")]
			public bool showDebug;

			public static EyeAdaptationSettings defaultSettings => new EyeAdaptationSettings
			{
				enabled = false,
				showDebug = false,
				middleGrey = 0.5f,
				min = -3f,
				max = 3f,
				speed = 1.5f
			};
		}

		public enum Tonemapper
		{
			ACES = 0,
			Curve = 1,
			Hable = 2,
			HejlDawson = 3,
			Photographic = 4,
			Reinhard = 5,
			Neutral = 6
		}

		[Serializable]
		public struct TonemappingSettings
		{
			public bool enabled;

			[Tooltip("Tonemapping technique to use. ACES is the recommended one.")]
			public Tonemapper tonemapper;

			[Min(0f)]
			[Tooltip("Adjusts the overall exposure of the scene.")]
			public float exposure;

			[Tooltip("Custom tonemapping curve.")]
			public AnimationCurve curve;

			[Range(-0.1f, 0.1f)]
			public float neutralBlackIn;

			[Range(1f, 20f)]
			public float neutralWhiteIn;

			[Range(-0.09f, 0.1f)]
			public float neutralBlackOut;

			[Range(1f, 19f)]
			public float neutralWhiteOut;

			[Range(0.1f, 20f)]
			public float neutralWhiteLevel;

			[Range(1f, 10f)]
			public float neutralWhiteClip;

			public static TonemappingSettings defaultSettings => new TonemappingSettings
			{
				enabled = false,
				tonemapper = Tonemapper.Neutral,
				exposure = 1f,
				curve = CurvesSettings.defaultCurve,
				neutralBlackIn = 0.02f,
				neutralWhiteIn = 10f,
				neutralBlackOut = 0f,
				neutralWhiteOut = 10f,
				neutralWhiteLevel = 5.3f,
				neutralWhiteClip = 10f
			};
		}

		[Serializable]
		public struct LUTSettings
		{
			public bool enabled;

			[Tooltip("Custom lookup texture (strip format, e.g. 256x16).")]
			public Texture texture;

			[Range(0f, 1f)]
			[Tooltip("Blending factor.")]
			public float contribution;

			public static LUTSettings defaultSettings => new LUTSettings
			{
				enabled = false,
				texture = null,
				contribution = 1f
			};
		}

		[Serializable]
		public struct ColorWheelsSettings
		{
			[ColorUsage(false)]
			public Color shadows;

			[ColorUsage(false)]
			public Color midtones;

			[ColorUsage(false)]
			public Color highlights;

			public static ColorWheelsSettings defaultSettings => new ColorWheelsSettings
			{
				shadows = Color.white,
				midtones = Color.white,
				highlights = Color.white
			};
		}

		[Serializable]
		public struct BasicsSettings
		{
			[Range(-2f, 2f)]
			[Tooltip("Sets the white balance to a custom color temperature.")]
			public float temperatureShift;

			[Range(-2f, 2f)]
			[Tooltip("Sets the white balance to compensate for a green or magenta tint.")]
			public float tint;

			[Space]
			[Range(-0.5f, 0.5f)]
			[Tooltip("Shift the hue of all colors.")]
			public float hue;

			[Range(0f, 2f)]
			[Tooltip("Pushes the intensity of all colors.")]
			public float saturation;

			[Range(-1f, 1f)]
			[Tooltip("Adjusts the saturation so that clipping is minimized as colors approach full saturation.")]
			public float vibrance;

			[Range(0f, 10f)]
			[Tooltip("Brightens or darkens all colors.")]
			public float value;

			[Space]
			[Range(0f, 2f)]
			[Tooltip("Expands or shrinks the overall range of tonal values.")]
			public float contrast;

			[Range(0.01f, 5f)]
			[Tooltip("Contrast gain curve. Controls the steepness of the curve.")]
			public float gain;

			[Range(0.01f, 5f)]
			[Tooltip("Applies a pow function to the source.")]
			public float gamma;

			public static BasicsSettings defaultSettings => new BasicsSettings
			{
				temperatureShift = 0f,
				tint = 0f,
				contrast = 1f,
				hue = 0f,
				saturation = 1f,
				value = 1f,
				vibrance = 0f,
				gain = 1f,
				gamma = 1f
			};
		}

		[Serializable]
		public struct ChannelMixerSettings
		{
			public int currentChannel;

			public Vector3[] channels;

			public static ChannelMixerSettings defaultSettings => new ChannelMixerSettings
			{
				currentChannel = 0,
				channels = new Vector3[3]
				{
					new Vector3(1f, 0f, 0f),
					new Vector3(0f, 1f, 0f),
					new Vector3(0f, 0f, 1f)
				}
			};
		}

		[Serializable]
		public struct CurvesSettings
		{
			[Curve]
			public AnimationCurve master;

			[Curve(1f, 0f, 0f, 1f)]
			public AnimationCurve red;

			[Curve(0f, 1f, 0f, 1f)]
			public AnimationCurve green;

			[Curve(0f, 1f, 1f, 1f)]
			public AnimationCurve blue;

			public static CurvesSettings defaultSettings => new CurvesSettings
			{
				master = defaultCurve,
				red = defaultCurve,
				green = defaultCurve,
				blue = defaultCurve
			};

			public static AnimationCurve defaultCurve => new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(1f, 1f, 1f, 1f));
		}

		public enum ColorGradingPrecision
		{
			Normal = 0x10,
			High = 0x20
		}

		[Serializable]
		public struct ColorGradingSettings
		{
			public bool enabled;

			[Tooltip("Internal LUT precision. \"Normal\" is 256x16, \"High\" is 1024x32. Prefer \"Normal\" on mobile devices.")]
			public ColorGradingPrecision precision;

			[Space]
			[ColorWheelGroup]
			public ColorWheelsSettings colorWheels;

			[Space]
			[IndentedGroup]
			public BasicsSettings basics;

			[Space]
			[ChannelMixer]
			public ChannelMixerSettings channelMixer;

			[Space]
			[IndentedGroup]
			public CurvesSettings curves;

			[Space]
			[Tooltip("Use dithering to try and minimize color banding in dark areas.")]
			public bool useDithering;

			[Tooltip("Displays the generated LUT in the top left corner of the GameView.")]
			public bool showDebug;

			public static ColorGradingSettings defaultSettings => new ColorGradingSettings
			{
				enabled = false,
				useDithering = false,
				showDebug = false,
				precision = ColorGradingPrecision.Normal,
				colorWheels = ColorWheelsSettings.defaultSettings,
				basics = BasicsSettings.defaultSettings,
				channelMixer = ChannelMixerSettings.defaultSettings,
				curves = CurvesSettings.defaultSettings
			};

			internal void Reset()
			{
				curves = CurvesSettings.defaultSettings;
			}
		}

		private enum Pass
		{
			LutGen = 0,
			AdaptationLog = 1,
			AdaptationExpBlend = 2,
			AdaptationExp = 3,
			TonemappingOff = 4,
			TonemappingACES = 5,
			TonemappingCurve = 6,
			TonemappingHable = 7,
			TonemappingHejlDawson = 8,
			TonemappingPhotographic = 9,
			TonemappingReinhard = 10,
			TonemappingNeutral = 11,
			AdaptationDebug = 12
		}

		[SerializeField]
		[SettingsGroup]
		private EyeAdaptationSettings m_EyeAdaptation = EyeAdaptationSettings.defaultSettings;

		[SerializeField]
		[SettingsGroup]
		private TonemappingSettings m_Tonemapping = TonemappingSettings.defaultSettings;

		[SerializeField]
		[SettingsGroup]
		private ColorGradingSettings m_ColorGrading = ColorGradingSettings.defaultSettings;

		[SerializeField]
		[SettingsGroup]
		private LUTSettings m_Lut = LUTSettings.defaultSettings;

		private Texture2D m_IdentityLut;

		private RenderTexture m_InternalLut;

		private Texture2D m_CurveTexture;

		private Texture2D m_TonemapperCurve;

		private float m_TonemapperCurveRange;

		[SerializeField]
		private Shader m_Shader;

		private Material m_Material;

		private bool m_Dirty = true;

		private bool m_TonemapperDirty = true;

		private RenderTexture m_SmallAdaptiveRt;

		private RenderTextureFormat m_AdaptiveRtFormat;

		private int m_AdaptationSpeed;

		private int m_MiddleGrey;

		private int m_AdaptationMin;

		private int m_AdaptationMax;

		private int m_LumTex;

		private int m_ToneCurveRange;

		private int m_ToneCurve;

		private int m_Exposure;

		private int m_NeutralTonemapperParams1;

		private int m_NeutralTonemapperParams2;

		private int m_WhiteBalance;

		private int m_Lift;

		private int m_Gamma;

		private int m_Gain;

		private int m_ContrastGainGamma;

		private int m_Vibrance;

		private int m_HSV;

		private int m_ChannelMixerRed;

		private int m_ChannelMixerGreen;

		private int m_ChannelMixerBlue;

		private int m_CurveTex;

		private int m_InternalLutTex;

		private int m_InternalLutParams;

		private int m_UserLutTex;

		private int m_UserLutParams;

		private RenderTexture[] m_AdaptRts;

		public EyeAdaptationSettings eyeAdaptation
		{
			get
			{
				return m_EyeAdaptation;
			}
			set
			{
				m_EyeAdaptation = value;
			}
		}

		public TonemappingSettings tonemapping
		{
			get
			{
				return m_Tonemapping;
			}
			set
			{
				m_Tonemapping = value;
				SetTonemapperDirty();
			}
		}

		public ColorGradingSettings colorGrading
		{
			get
			{
				return m_ColorGrading;
			}
			set
			{
				m_ColorGrading = value;
				SetDirty();
			}
		}

		public LUTSettings lut
		{
			get
			{
				return m_Lut;
			}
			set
			{
				m_Lut = value;
			}
		}

		private Texture2D identityLut
		{
			get
			{
				if (m_IdentityLut == null || m_IdentityLut.height != lutSize)
				{
					UnityEngine.Object.DestroyImmediate(m_IdentityLut);
					m_IdentityLut = GenerateIdentityLut(lutSize);
				}
				return m_IdentityLut;
			}
		}

		private RenderTexture internalLutRt
		{
			get
			{
				if (m_InternalLut == null || !m_InternalLut.IsCreated() || m_InternalLut.height != lutSize)
				{
					UnityEngine.Object.DestroyImmediate(m_InternalLut);
					m_InternalLut = new RenderTexture(lutSize * lutSize, lutSize, 0, RenderTextureFormat.ARGB32)
					{
						name = "Internal LUT",
						filterMode = FilterMode.Bilinear,
						anisoLevel = 0,
						hideFlags = HideFlags.DontSave
					};
				}
				return m_InternalLut;
			}
		}

		private Texture2D curveTexture
		{
			get
			{
				if (m_CurveTexture == null)
				{
					m_CurveTexture = new Texture2D(256, 1, TextureFormat.ARGB32, mipChain: false, linear: true)
					{
						name = "Curve texture",
						wrapMode = TextureWrapMode.Clamp,
						filterMode = FilterMode.Bilinear,
						anisoLevel = 0,
						hideFlags = HideFlags.DontSave
					};
				}
				return m_CurveTexture;
			}
		}

		private Texture2D tonemapperCurve
		{
			get
			{
				if (m_TonemapperCurve == null)
				{
					TextureFormat textureFormat = TextureFormat.RGB24;
					if (SystemInfo.SupportsTextureFormat(TextureFormat.RFloat))
					{
						textureFormat = TextureFormat.RFloat;
					}
					else if (SystemInfo.SupportsTextureFormat(TextureFormat.RHalf))
					{
						textureFormat = TextureFormat.RHalf;
					}
					m_TonemapperCurve = new Texture2D(256, 1, textureFormat, mipChain: false, linear: true)
					{
						name = "Tonemapper curve texture",
						wrapMode = TextureWrapMode.Clamp,
						filterMode = FilterMode.Bilinear,
						anisoLevel = 0,
						hideFlags = HideFlags.DontSave
					};
				}
				return m_TonemapperCurve;
			}
		}

		public Shader shader
		{
			get
			{
				if (m_Shader == null)
				{
					m_Shader = Shader.Find("Hidden/TonemappingColorGrading");
				}
				return m_Shader;
			}
		}

		public Material material
		{
			get
			{
				if (m_Material == null)
				{
					m_Material = ImageEffectHelper.CheckShaderAndCreateMaterial(shader);
				}
				return m_Material;
			}
		}

		public bool isGammaColorSpace => QualitySettings.activeColorSpace == ColorSpace.Gamma;

		public int lutSize => (int)colorGrading.precision;

		public bool validRenderTextureFormat { get; private set; }

		public bool validUserLutSize { get; private set; }

		public void SetDirty()
		{
			m_Dirty = true;
		}

		public void SetTonemapperDirty()
		{
			m_TonemapperDirty = true;
		}

		private void Awake()
		{
			m_AdaptationSpeed = Shader.PropertyToID("_AdaptationSpeed");
			m_MiddleGrey = Shader.PropertyToID("_MiddleGrey");
			m_AdaptationMin = Shader.PropertyToID("_AdaptationMin");
			m_AdaptationMax = Shader.PropertyToID("_AdaptationMax");
			m_LumTex = Shader.PropertyToID("_LumTex");
			m_ToneCurveRange = Shader.PropertyToID("_ToneCurveRange");
			m_ToneCurve = Shader.PropertyToID("_ToneCurve");
			m_Exposure = Shader.PropertyToID("_Exposure");
			m_NeutralTonemapperParams1 = Shader.PropertyToID("_NeutralTonemapperParams1");
			m_NeutralTonemapperParams2 = Shader.PropertyToID("_NeutralTonemapperParams2");
			m_WhiteBalance = Shader.PropertyToID("_WhiteBalance");
			m_Lift = Shader.PropertyToID("_Lift");
			m_Gamma = Shader.PropertyToID("_Gamma");
			m_Gain = Shader.PropertyToID("_Gain");
			m_ContrastGainGamma = Shader.PropertyToID("_ContrastGainGamma");
			m_Vibrance = Shader.PropertyToID("_Vibrance");
			m_HSV = Shader.PropertyToID("_HSV");
			m_ChannelMixerRed = Shader.PropertyToID("_ChannelMixerRed");
			m_ChannelMixerGreen = Shader.PropertyToID("_ChannelMixerGreen");
			m_ChannelMixerBlue = Shader.PropertyToID("_ChannelMixerBlue");
			m_CurveTex = Shader.PropertyToID("_CurveTex");
			m_InternalLutTex = Shader.PropertyToID("_InternalLutTex");
			m_InternalLutParams = Shader.PropertyToID("_InternalLutParams");
			m_UserLutTex = Shader.PropertyToID("_UserLutTex");
			m_UserLutParams = Shader.PropertyToID("_UserLutParams");
		}

		private void OnEnable()
		{
			if (!ImageEffectHelper.IsSupported(shader, needDepth: false, needHdr: true, this))
			{
				base.enabled = false;
				return;
			}
			SetDirty();
			SetTonemapperDirty();
		}

		private void OnDisable()
		{
			if (m_Material != null)
			{
				UnityEngine.Object.DestroyImmediate(m_Material);
			}
			if (m_IdentityLut != null)
			{
				UnityEngine.Object.DestroyImmediate(m_IdentityLut);
			}
			if (m_InternalLut != null)
			{
				UnityEngine.Object.DestroyImmediate(internalLutRt);
			}
			if (m_SmallAdaptiveRt != null)
			{
				UnityEngine.Object.DestroyImmediate(m_SmallAdaptiveRt);
			}
			if (m_CurveTexture != null)
			{
				UnityEngine.Object.DestroyImmediate(m_CurveTexture);
			}
			if (m_TonemapperCurve != null)
			{
				UnityEngine.Object.DestroyImmediate(m_TonemapperCurve);
			}
			m_Material = null;
			m_IdentityLut = null;
			m_InternalLut = null;
			m_SmallAdaptiveRt = null;
			m_CurveTexture = null;
			m_TonemapperCurve = null;
		}

		private void OnValidate()
		{
			SetDirty();
			SetTonemapperDirty();
		}

		private static Texture2D GenerateIdentityLut(int dim)
		{
			Color[] array = new Color[dim * dim * dim];
			float num = 1f / ((float)dim - 1f);
			for (int i = 0; i < dim; i++)
			{
				for (int j = 0; j < dim; j++)
				{
					for (int k = 0; k < dim; k++)
					{
						array[i + j * dim + k * dim * dim] = new Color((float)i * num, Mathf.Abs((float)k * num), (float)j * num, 1f);
					}
				}
			}
			Texture2D texture2D = new Texture2D(dim * dim, dim, TextureFormat.RGB24, mipChain: false, linear: true);
			texture2D.name = "Identity LUT";
			texture2D.filterMode = FilterMode.Bilinear;
			texture2D.anisoLevel = 0;
			texture2D.hideFlags = HideFlags.DontSave;
			texture2D.SetPixels(array);
			texture2D.Apply();
			return texture2D;
		}

		private float StandardIlluminantY(float x)
		{
			return 2.87f * x - 3f * x * x - 0.27509508f;
		}

		private Vector3 CIExyToLMS(float x, float y)
		{
			float num = 1f;
			float num2 = num * x / y;
			float num3 = num * (1f - x - y) / y;
			float x2 = 0.7328f * num2 + 0.4296f * num - 0.1624f * num3;
			float y2 = -0.7036f * num2 + 1.6975f * num + 0.0061f * num3;
			float z = 0.003f * num2 + 0.0136f * num + 0.9834f * num3;
			return new Vector3(x2, y2, z);
		}

		private Vector3 GetWhiteBalance()
		{
			float temperatureShift = colorGrading.basics.temperatureShift;
			float tint = colorGrading.basics.tint;
			float x = 0.31271f - temperatureShift * ((temperatureShift < 0f) ? 0.1f : 0.05f);
			float y = StandardIlluminantY(x) + tint * 0.05f;
			Vector3 vector = new Vector3(0.949237f, 1.03542f, 1.08728f);
			Vector3 vector2 = CIExyToLMS(x, y);
			return new Vector3(vector.x / vector2.x, vector.y / vector2.y, vector.z / vector2.z);
		}

		private static Color NormalizeColor(Color c)
		{
			float num = (c.r + c.g + c.b) / 3f;
			if (Mathf.Approximately(num, 0f))
			{
				return new Color(1f, 1f, 1f, 1f);
			}
			return new Color
			{
				r = c.r / num,
				g = c.g / num,
				b = c.b / num,
				a = 1f
			};
		}

		private void GenerateLiftGammaGain(out Color lift, out Color gamma, out Color gain)
		{
			Color color = NormalizeColor(colorGrading.colorWheels.shadows);
			Color color2 = NormalizeColor(colorGrading.colorWheels.midtones);
			Color color3 = NormalizeColor(colorGrading.colorWheels.highlights);
			float num = (color.r + color.g + color.b) / 3f;
			float num2 = (color2.r + color2.g + color2.b) / 3f;
			float num3 = (color3.r + color3.g + color3.b) / 3f;
			float r = (color.r - num) * 0.1f;
			float g = (color.g - num) * 0.1f;
			float b = (color.b - num) * 0.1f;
			float b2 = Mathf.Pow(2f, (color2.r - num2) * 0.5f);
			float b3 = Mathf.Pow(2f, (color2.g - num2) * 0.5f);
			float b4 = Mathf.Pow(2f, (color2.b - num2) * 0.5f);
			float r2 = Mathf.Pow(2f, (color3.r - num3) * 0.5f);
			float g2 = Mathf.Pow(2f, (color3.g - num3) * 0.5f);
			float b5 = Mathf.Pow(2f, (color3.b - num3) * 0.5f);
			float r3 = 1f / Mathf.Max(0.01f, b2);
			float g3 = 1f / Mathf.Max(0.01f, b3);
			float b6 = 1f / Mathf.Max(0.01f, b4);
			lift = new Color(r, g, b);
			gamma = new Color(r3, g3, b6);
			gain = new Color(r2, g2, b5);
		}

		private void GenCurveTexture()
		{
			AnimationCurve master = colorGrading.curves.master;
			AnimationCurve red = colorGrading.curves.red;
			AnimationCurve green = colorGrading.curves.green;
			AnimationCurve blue = colorGrading.curves.blue;
			Color[] array = new Color[256];
			for (float num = 0f; num <= 1f; num += 1f / 255f)
			{
				float a = Mathf.Clamp(master.Evaluate(num), 0f, 1f);
				float r = Mathf.Clamp(red.Evaluate(num), 0f, 1f);
				float g = Mathf.Clamp(green.Evaluate(num), 0f, 1f);
				float b = Mathf.Clamp(blue.Evaluate(num), 0f, 1f);
				array[(int)Mathf.Floor(num * 255f)] = new Color(r, g, b, a);
			}
			curveTexture.SetPixels(array);
			curveTexture.Apply();
		}

		private bool CheckUserLut()
		{
			validUserLutSize = lut.texture.height == (int)Mathf.Sqrt(lut.texture.width);
			return validUserLutSize;
		}

		private bool CheckSmallAdaptiveRt()
		{
			if (m_SmallAdaptiveRt != null)
			{
				return false;
			}
			m_AdaptiveRtFormat = RenderTextureFormat.ARGBHalf;
			if (SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGHalf))
			{
				m_AdaptiveRtFormat = RenderTextureFormat.RGHalf;
			}
			m_SmallAdaptiveRt = new RenderTexture(1, 1, 0, m_AdaptiveRtFormat);
			m_SmallAdaptiveRt.hideFlags = HideFlags.DontSave;
			return true;
		}

		private void OnGUI()
		{
			if (Event.current.type == EventType.Repaint)
			{
				int num = 0;
				if (m_InternalLut != null && colorGrading.enabled && colorGrading.showDebug)
				{
					Graphics.DrawTexture(new Rect(0f, num, lutSize * lutSize, lutSize), internalLutRt);
					num += lutSize;
				}
				if (m_SmallAdaptiveRt != null && eyeAdaptation.enabled && eyeAdaptation.showDebug)
				{
					m_Material.SetPass(12);
					Graphics.DrawTexture(new Rect(0f, num, 256f, 16f), m_SmallAdaptiveRt, m_Material);
				}
			}
		}

		[ImageEffectTransformsToLDR]
		private void OnRenderImage(RenderTexture source, RenderTexture destination)
		{
			material.shaderKeywords = null;
			RenderTexture renderTexture = null;
			if (eyeAdaptation.enabled)
			{
				bool flag = CheckSmallAdaptiveRt();
				int num = ((source.width < source.height) ? source.width : source.height);
				int num2 = num | (num >> 1);
				int num3 = num2 | (num2 >> 2);
				int num4 = num3 | (num3 >> 4);
				int num5 = num4 | (num4 >> 8);
				int num6 = num5 | (num5 >> 16);
				int num7 = num6 - (num6 >> 1);
				renderTexture = RenderTexture.GetTemporary(num7, num7, 0, m_AdaptiveRtFormat);
				Graphics.Blit(source, renderTexture);
				int num8 = (int)Mathf.Log(renderTexture.width, 2f);
				int num9 = 2;
				if (m_AdaptRts == null || m_AdaptRts.Length != num8)
				{
					m_AdaptRts = new RenderTexture[num8];
				}
				for (int i = 0; i < num8; i++)
				{
					m_AdaptRts[i] = RenderTexture.GetTemporary(renderTexture.width / num9, renderTexture.width / num9, 0, m_AdaptiveRtFormat);
					num9 <<= 1;
				}
				RenderTexture source2 = m_AdaptRts[num8 - 1];
				Graphics.Blit(renderTexture, m_AdaptRts[0], material, 1);
				for (int j = 0; j < num8 - 1; j++)
				{
					Graphics.Blit(m_AdaptRts[j], m_AdaptRts[j + 1]);
					source2 = m_AdaptRts[j + 1];
				}
				m_SmallAdaptiveRt.MarkRestoreExpected();
				material.SetFloat(m_AdaptationSpeed, Mathf.Max(eyeAdaptation.speed, 0.001f));
				Graphics.Blit(source2, m_SmallAdaptiveRt, material, flag ? 3 : 2);
				material.SetFloat(m_MiddleGrey, eyeAdaptation.middleGrey);
				material.SetFloat(m_AdaptationMin, Mathf.Pow(2f, eyeAdaptation.min));
				material.SetFloat(m_AdaptationMax, Mathf.Pow(2f, eyeAdaptation.max));
				material.SetTexture(m_LumTex, m_SmallAdaptiveRt);
				material.EnableKeyword("ENABLE_EYE_ADAPTATION");
			}
			int num10 = 4;
			if (tonemapping.enabled)
			{
				if (tonemapping.tonemapper == Tonemapper.Curve)
				{
					if (m_TonemapperDirty)
					{
						float num11 = 1f;
						if (tonemapping.curve.length > 0)
						{
							num11 = tonemapping.curve[tonemapping.curve.length - 1].time;
							for (float num12 = 0f; num12 <= 1f; num12 += 1f / 255f)
							{
								float num13 = tonemapping.curve.Evaluate(num12 * num11);
								tonemapperCurve.SetPixel(Mathf.FloorToInt(num12 * 255f), 0, new Color(num13, num13, num13));
							}
							tonemapperCurve.Apply();
						}
						m_TonemapperCurveRange = 1f / num11;
						m_TonemapperDirty = false;
					}
					material.SetFloat(m_ToneCurveRange, m_TonemapperCurveRange);
					material.SetTexture(m_ToneCurve, tonemapperCurve);
				}
				else if (tonemapping.tonemapper == Tonemapper.Neutral)
				{
					float num14 = tonemapping.neutralBlackIn * 20f + 1f;
					float num15 = tonemapping.neutralBlackOut * 10f + 1f;
					float num16 = tonemapping.neutralWhiteIn / 20f;
					float num17 = 1f - tonemapping.neutralWhiteOut / 20f;
					float t = num14 / num15;
					float t2 = num16 / num17;
					float y = Mathf.Max(0f, Mathf.LerpUnclamped(0.57f, 0.37f, t));
					float z = Mathf.LerpUnclamped(0.01f, 0.24f, t2);
					float w = Mathf.Max(0f, Mathf.LerpUnclamped(0.02f, 0.2f, t));
					material.SetVector(m_NeutralTonemapperParams1, new Vector4(0.2f, y, z, w));
					material.SetVector(m_NeutralTonemapperParams2, new Vector4(0.02f, 0.3f, tonemapping.neutralWhiteLevel, tonemapping.neutralWhiteClip / 10f));
				}
				material.SetFloat(m_Exposure, tonemapping.exposure);
				num10 = (int)(num10 + (tonemapping.tonemapper + 1));
			}
			if (colorGrading.enabled)
			{
				if (m_Dirty || !m_InternalLut.IsCreated())
				{
					GenerateLiftGammaGain(out var lift, out var gamma, out var gain);
					GenCurveTexture();
					material.SetVector(m_WhiteBalance, GetWhiteBalance());
					material.SetVector(m_Lift, lift);
					material.SetVector(m_Gamma, gamma);
					material.SetVector(m_Gain, gain);
					material.SetVector(m_ContrastGainGamma, new Vector3(colorGrading.basics.contrast, colorGrading.basics.gain, 1f / colorGrading.basics.gamma));
					material.SetFloat(m_Vibrance, colorGrading.basics.vibrance);
					material.SetVector(m_HSV, new Vector4(colorGrading.basics.hue, colorGrading.basics.saturation, colorGrading.basics.value));
					material.SetVector(m_ChannelMixerRed, colorGrading.channelMixer.channels[0]);
					material.SetVector(m_ChannelMixerGreen, colorGrading.channelMixer.channels[1]);
					material.SetVector(m_ChannelMixerBlue, colorGrading.channelMixer.channels[2]);
					material.SetTexture(m_CurveTex, curveTexture);
					internalLutRt.MarkRestoreExpected();
					Graphics.Blit(identityLut, internalLutRt, material, 0);
					m_Dirty = false;
				}
				material.EnableKeyword("ENABLE_COLOR_GRADING");
				if (colorGrading.useDithering)
				{
					material.EnableKeyword("ENABLE_DITHERING");
				}
				material.SetTexture(m_InternalLutTex, internalLutRt);
				material.SetVector(m_InternalLutParams, new Vector3(1f / (float)internalLutRt.width, 1f / (float)internalLutRt.height, (float)internalLutRt.height - 1f));
			}
			if (lut.enabled && lut.texture != null && CheckUserLut())
			{
				material.SetTexture(m_UserLutTex, lut.texture);
				material.SetVector(m_UserLutParams, new Vector4(1f / (float)lut.texture.width, 1f / (float)lut.texture.height, (float)lut.texture.height - 1f, lut.contribution));
				material.EnableKeyword("ENABLE_USER_LUT");
			}
			Graphics.Blit(source, destination, material, num10);
			if (eyeAdaptation.enabled)
			{
				for (int k = 0; k < m_AdaptRts.Length; k++)
				{
					RenderTexture.ReleaseTemporary(m_AdaptRts[k]);
				}
				RenderTexture.ReleaseTemporary(renderTexture);
			}
		}

		public Texture2D BakeLUT()
		{
			Texture2D texture2D = new Texture2D(internalLutRt.width, internalLutRt.height, TextureFormat.RGB24, mipChain: false, linear: true);
			RenderTexture.active = internalLutRt;
			texture2D.ReadPixels(new Rect(0f, 0f, texture2D.width, texture2D.height), 0, 0);
			RenderTexture.active = null;
			return texture2D;
		}
	}
}
