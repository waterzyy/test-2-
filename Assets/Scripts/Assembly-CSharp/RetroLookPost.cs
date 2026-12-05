using UnityEngine;

[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Post Retro Look")]
public class RetroLookPost : MonoBehaviour
{
	public bool developmentMode = true;

	public PresetScriptableObject referenceScr;

	public Preset tempPreset;

	private bool previous;

	private float time_;

	private RenderTexture tempPass;

	private RenderTexture zeroPass;

	private RenderTexture texPass12;

	private RenderTexture texPass23;

	private RenderTexture texLast;

	private RenderTexture texFeedback;

	private RenderTexture texFeedback2;

	private RenderTexture myRenderTexture;

	private RenderTexture bypassRT;

	private RenderTexture texClear;

	private RenderTexture texTape;

	private int max_curve_length = 50;

	private Texture2D texCurves;

	private Vector4 curvesOffest = new Vector4(0f, 0f, 0f, 0f);

	private float[,] curvesData = new float[50, 3];

	private Camera cam;

	private void CreateMaterials()
	{
		tempPreset.m_1 = newMat(tempPreset.sh_first, "RetroLook/First_RetroLook");
		tempPreset.m_2 = newMat(tempPreset.sh_second, "RetroLook/Second_RetroLook");
		tempPreset.m_3 = newMat(tempPreset.sh_third, "RetroLook/Third_RetroLook");
		tempPreset.m_4 = newMat(tempPreset.sh_fourth, "RetroLook/Forth_RetroLook");
		tempPreset.m_clear = newMat(tempPreset.sh_clear, "RetroLook/ResetRetroLook");
		tempPreset.m_tape_noise = newMat(tempPreset.sh_tape, "RetroLook/Tape_RetroLook");
		if (tempPreset.b_Mode == 3)
		{
			Curves();
		}
	}

	private void Awake()
	{
		if (base.isActiveAndEnabled)
		{
			if ((bool)referenceScr)
			{
				if (developmentMode)
				{
					tempPreset = referenceScr.currPreset;
				}
				else
				{
					tempPreset = new Preset();
					tempPreset = referenceScr.currPreset.ShallowCopy();
				}
			}
			tempPreset._bottomNoiseMat = new Material(Shader.Find("RetroLook/BottomNoiseEffect"));
			tempPreset._bottomNoiseMat.SetTexture("_SecondaryTex", tempPreset._VHSNoise);
			if (tempPreset.b_Mode == 3)
			{
				Curves();
			}
			if (tempPreset._enableTVmode)
			{
				previous = tempPreset._scan;
				tempPreset._VHS_Material = new Material(Shader.Find("RetroLook/VHS_RetroLook"));
				if (tempPreset._scan)
				{
					tempPreset._VHS_Material.shader = Shader.Find("RetroLook/VHSwithLines_RetroLook");
				}
				tempPreset._VHS_Material.SetFloat("_OffsetPosY", tempPreset._verticalOffset);
				tempPreset._TV_Material = new Material(Shader.Find("RetroLook/TV_RetroLook"));
			}
		}
		cam = GetComponent<Camera>();
		cam.forceIntoRenderTexture = false;
	}

	private Material newMat(Shader ref_shader, string shader_path)
	{
		if ((bool)ref_shader)
		{
			return new Material(ref_shader);
		}
		return new Material(Shader.Find(shader_path))
		{
			hideFlags = HideFlags.DontSave
		};
	}

	private void CreateTextures(RenderTexture src)
	{
		texClear = CreateNewTexture(texClear, src);
		texClear.Create();
		texPass12 = CreateNewTexture(texPass12, src);
		texPass12.Create();
		texPass23 = CreateNewTexture(texPass23, src);
		texPass23.Create();
		texFeedback = CreateNewTexture(texFeedback, src, HideFlags.DontSave);
		texFeedback.Create();
		texFeedback2 = CreateNewTexture(texFeedback2, src, HideFlags.DontSave);
		texFeedback2.Create();
		texLast = CreateNewTexture(texLast, src, HideFlags.DontSave);
		texLast.Create();
		Graphics.Blit(texClear, texFeedback, tempPreset.m_clear);
		Graphics.Blit(texClear, texFeedback2, tempPreset.m_clear);
		Graphics.Blit(texClear, texLast, tempPreset.m_clear);
	}

	private void OnPreRender()
	{
		if (developmentMode)
		{
			tempPreset = referenceScr.currPreset;
		}
		myRenderTexture = RenderTexture.GetTemporary(Screen.width, Screen.height, 16);
		cam.targetTexture = myRenderTexture;
	}

	private void OnPostRender()
	{
		cam.targetTexture = null;
		if (tempPreset.m_1 == null)
		{
			CreateMaterials();
		}
		if (texPass12 == null || myRenderTexture.width != texPass12.width || myRenderTexture.height != texPass12.height)
		{
			CreateTextures(myRenderTexture);
		}
		if (tempPreset._bottomNoiseMat == null)
		{
			tempPreset._bottomNoiseMat = new Material(Shader.Find("RetroLook/BottomNoiseEffect"));
			tempPreset._bottomNoiseMat.SetTexture("_SecondaryTex", tempPreset._VHSNoise);
		}
		if (zeroPass == null)
		{
			zeroPass = new RenderTexture(myRenderTexture.width, myRenderTexture.height, myRenderTexture.depth);
		}
		tempPreset._bottomNoiseMat.SetFloat("_OffsetNoiseX", Random.Range(0f, 1f));
		float num = tempPreset._bottomNoiseMat.GetFloat("_OffsetNoiseY");
		tempPreset._bottomNoiseMat.SetFloat("_OffsetNoiseY", num + Random.Range(-0.05f, 0.05f));
		if (tempPreset.useBottomNoise)
		{
			tempPreset._bottomNoiseMat.EnableKeyword("NOISE_BOTTOM_ON");
		}
		else
		{
			tempPreset._bottomNoiseMat.DisableKeyword("NOISE_BOTTOM_ON");
		}
		if (tempPreset.useBottomStretch)
		{
			tempPreset._bottomNoiseMat.EnableKeyword("BOTTOM_STRETCH_ON");
		}
		else
		{
			tempPreset._bottomNoiseMat.DisableKeyword("BOTTOM_STRETCH_ON");
		}
		tempPreset._bottomNoiseMat.SetFloat("_NoiseBottomHeight", tempPreset.bottomHeight);
		tempPreset._bottomNoiseMat.SetFloat("_NoiseBottomIntensity", tempPreset.bottomIntensity);
		if (tempPreset._enableTVmode)
		{
			Graphics.Blit(myRenderTexture, zeroPass, tempPreset._bottomNoiseMat);
		}
		else
		{
			Graphics.Blit(myRenderTexture, zeroPass, tempPreset._bottomNoiseMat);
			Graphics.Blit(zeroPass, myRenderTexture, tempPreset._bottomNoiseMat);
		}
		if (tempPreset._enableTVmode)
		{
			if (tempPreset._VHS_Material == null)
			{
				tempPreset._VHS_Material = new Material(Shader.Find("RetroLook/VHS_RetroLook"));
				tempPreset._TV_Material = new Material(Shader.Find("RetroLook/TV_RetroLook"));
			}
			if (previous != tempPreset._scan)
			{
				previous = tempPreset._scan;
				if (tempPreset._scan)
				{
					tempPreset._VHS_Material.shader = Shader.Find("RetroLook/VHSwithLines_RetroLook");
				}
				else
				{
					tempPreset._VHS_Material.shader = Shader.Find("RetroLook/VHS_RetroLook");
				}
			}
			if (tempPreset._scan)
			{
				tempPreset._VHS_Material.SetColor("_ScanLinesColor", tempPreset._scanLinesColor);
				tempPreset._VHS_Material.SetFloat("_ScanLines", tempPreset._adjustLines);
			}
			else
			{
				tempPreset._VHS_Material.shader = Shader.Find("RetroLook/VHS_RetroLook");
			}
			if (Random.Range(0f, 100f - tempPreset._VerticalOffsetFrequency) <= 5f)
			{
				if (tempPreset._verticalOffset == 0f)
				{
					tempPreset._VHS_Material.SetFloat("_OffsetPosY", tempPreset._verticalOffset);
				}
				if (tempPreset._verticalOffset > 0f)
				{
					tempPreset._VHS_Material.SetFloat("_OffsetPosY", tempPreset._verticalOffset - Random.Range(0f, tempPreset._verticalOffset));
				}
				else if (tempPreset._verticalOffset < 0f)
				{
					tempPreset._VHS_Material.SetFloat("_OffsetPosY", tempPreset._verticalOffset + Random.Range(0f, 0f - tempPreset._verticalOffset));
				}
			}
			tempPreset._VHS_Material.SetFloat("_OffsetDistortion", tempPreset._OffsetDistortion);
			tempPreset._VHS_Material.SetFloat("_OffsetColor", tempPreset._offsetColor);
			tempPreset._VHS_Material.SetFloat("_OffsetNoiseX", Random.Range(0f, 0.6f));
			tempPreset._VHS_Material.SetTexture("_SecondaryTex", tempPreset._VHSNoise);
			float num2 = tempPreset._VHS_Material.GetFloat("_OffsetNoiseY");
			tempPreset._VHS_Material.SetFloat("_OffsetNoiseY", num2 + Random.Range(-0.03f, 0.03f));
			tempPreset._VHS_Material.SetFloat("_Intensity", tempPreset._textureIntensity);
			tempPreset._offsetColor = tempPreset._VHS_Material.GetFloat("_OffsetColor");
			tempPreset._TV_Material.SetFloat("hardScan", tempPreset._hardScan);
			tempPreset._TV_Material.SetFloat("resScale", tempPreset._resolution);
			tempPreset._TV_Material.SetFloat("maskDark", tempPreset.maskDark);
			tempPreset._TV_Material.SetFloat("maskLight", tempPreset.maskLight);
			tempPreset._TV_Material.SetVector("warp", tempPreset.warp);
			if (tempPass == null)
			{
				tempPass = new RenderTexture(myRenderTexture.width, myRenderTexture.height, myRenderTexture.depth);
			}
			Graphics.Blit(zeroPass, tempPass, tempPreset._VHS_Material);
			Graphics.Blit(tempPass, myRenderTexture, tempPreset._TV_Material);
		}
		float num3 = tempPreset.b_ScreenLinesNum;
		if (num3 <= 0f)
		{
			num3 = myRenderTexture.height;
		}
		if ((tempPreset.f_TapeNoise || tempPreset.f_Granularity || tempPreset.f_LineNoise) && (texTape == null || (float)texTape.height != Mathf.Min(tempPreset.n_NoiseLinesAmountY, num3)))
		{
			int num4 = (int)Mathf.Min(tempPreset.n_NoiseLinesAmountY, num3);
			int width = (int)((float)num4 * (float)myRenderTexture.width / (float)myRenderTexture.height);
			Object.DestroyImmediate(texTape);
			texTape = new RenderTexture(width, num4, 0);
			texTape.hideFlags = HideFlags.HideAndDontSave;
			texTape.filterMode = FilterMode.Point;
			texTape.Create();
			Graphics.Blit(texClear, texTape, tempPreset.m_tape_noise);
		}
		if (tempPreset.independentTimeOn)
		{
			time_ = Time.unscaledTime;
		}
		else
		{
			time_ = Time.time;
		}
		tempPreset.m_1.SetFloat("time_", time_);
		tempPreset.m_1.SetFloat("screenLinesNum", num3);
		tempPreset.m_1.SetFloat("noiseLinesNum", tempPreset.n_NoiseLinesAmountY);
		tempPreset.m_1.SetFloat("noiseQuantizeX", tempPreset.n_NoiseSignalProcessing);
		ParamSwitch(tempPreset.m_1, tempPreset.f_Granularity, "VHS_FILMGRAIN_ON");
		ParamSwitch(tempPreset.m_1, tempPreset.f_TapeNoise, "VHS_TAPENOISE_ON");
		ParamSwitch(tempPreset.m_1, tempPreset.f_LineNoise, "VHS_LINENOISE_ON");
		ParamSwitch(tempPreset.m_1, tempPreset.j_JitterHorizontal, "VHS_JITTER_H_ON");
		tempPreset.m_1.SetFloat("jitterHAmount", tempPreset.j_JitterHorizAmount);
		ParamSwitch(tempPreset.m_1, tempPreset.j_JitterVertical, "VHS_JITTER_V_ON");
		tempPreset.m_1.SetFloat("jitterVAmount", tempPreset.j_VertAmount);
		tempPreset.m_1.SetFloat("jitterVSpeed", tempPreset.j_VertSpeed);
		ParamSwitch(tempPreset.m_1, tempPreset.j_LinesFloat, "VHS_LINESFLOAT_ON");
		tempPreset.m_1.SetFloat("linesFloatSpeed", tempPreset.j_LinesSpeed);
		ParamSwitch(tempPreset.m_1, tempPreset.j_TwitchHorizontal, "VHS_TWITCH_H_ON");
		tempPreset.m_1.SetFloat("twitchHFreq", tempPreset.j_TwitchHorizFreq);
		ParamSwitch(tempPreset.m_1, tempPreset.j_TwitchVertical, "VHS_TWITCH_V_ON");
		tempPreset.m_1.SetFloat("twitchVFreq", tempPreset.j_TwitchVertFreq);
		ParamSwitch(tempPreset.m_1, tempPreset.j_ScanLines, "VHS_SCANLINES_ON");
		tempPreset.m_1.SetFloat("scanLineWidth", tempPreset.j_ScanLinesWidth);
		ParamSwitch(tempPreset.m_1, tempPreset.f_SignalNoise, "VHS_YIQNOISE_ON");
		tempPreset.m_1.SetFloat("signalNoisePower", tempPreset.f_SignalNoisePower);
		tempPreset.m_1.SetFloat("signalNoiseAmount", tempPreset.f_SignalNoiseAmount);
		ParamSwitch(tempPreset.m_1, tempPreset.j_Stretch, "VHS_STRETCH_ON");
		ParamSwitch(tempPreset.m_1, tempPreset.f_Fisheye, "VHS_FISHEYE_ON");
		tempPreset.m_1.SetFloat("cutoffX", tempPreset.f_CutoffX);
		tempPreset.m_1.SetFloat("cutoffY", tempPreset.f_CutoffY);
		tempPreset.m_1.SetFloat("cutoffFadeX", tempPreset.f_FadeX);
		tempPreset.m_1.SetFloat("cutoffFadeY", tempPreset.f_FadeY);
		tempPreset.m_2.SetFloat("time_", time_);
		tempPreset.m_2.SetFloat("screenLinesNum", num3);
		ParamSwitch(tempPreset.m_2, tempPreset.b_Bleed, "VHS_BLEED_ON");
		tempPreset.m_2.DisableKeyword("VHS_OLD_THREE_PHASE");
		tempPreset.m_2.DisableKeyword("VHS_THREE_PHASE");
		tempPreset.m_2.DisableKeyword("VHS_TWO_PHASE");
		if (tempPreset.b_Mode == 0)
		{
			tempPreset.m_2.EnableKeyword("VHS_OLD_THREE_PHASE");
		}
		else if (tempPreset.b_Mode == 1)
		{
			tempPreset.m_2.EnableKeyword("VHS_THREE_PHASE");
		}
		else if (tempPreset.b_Mode == 2)
		{
			tempPreset.m_2.EnableKeyword("VHS_TWO_PHASE");
		}
		else if (tempPreset.b_Mode == 3 && tempPreset.b_BleedCurveEditMode)
		{
			Curves();
		}
		tempPreset.m_2.SetTexture("_CurvesTex", texCurves);
		tempPreset.m_2.SetVector("curvesOffest", curvesOffest);
		tempPreset.m_2.SetInt("bleedLength", tempPreset.b_BleedLength);
		ParamSwitch(tempPreset.m_2, tempPreset.b_Mode == 3, "VHS_CUSTOM_BLEED_ON");
		ParamSwitch(tempPreset.m_2, tempPreset.b_BleedDebug, "VHS_DEBUG_BLEEDING_ON");
		tempPreset.m_2.SetFloat("bleedAmount", tempPreset.b_BleedAmount);
		ParamSwitch(tempPreset.m_2, tempPreset.f_Fisheye, "VHS_FISHEYE_ON");
		ParamSwitch(tempPreset.m_2, tempPreset.f_FisheyeType == 1, "VHS_FISHEYE_HYPERSPACE");
		tempPreset.m_2.SetFloat("fisheyeBend", tempPreset.f_FisheyeBend);
		tempPreset.m_2.SetFloat("fisheyeSize", tempPreset.f_FisheyeSize);
		ParamSwitch(tempPreset.m_2, tempPreset.v_Vignette, "VHS_VIGNETTE_ON");
		tempPreset.m_2.SetFloat("vignetteAmount", tempPreset.v_VignetteAmount);
		tempPreset.m_2.SetFloat("vignetteSpeed", tempPreset.v_VignetteSpeed);
		ParamSwitch(tempPreset.m_2, tempPreset.p_PictureCorrection, "VHS_SIGNAL_TWEAK_ON");
		tempPreset.m_2.SetFloat("signalAdjustY", tempPreset.p_PictureCorr1);
		tempPreset.m_2.SetFloat("signalAdjustI", tempPreset.p_PictureCorr2);
		tempPreset.m_2.SetFloat("signalAdjustQ", tempPreset.p_PictureCorr3);
		tempPreset.m_2.SetFloat("signalShiftY", tempPreset.p_PictureShift1);
		tempPreset.m_2.SetFloat("signalShiftI", tempPreset.p_PictureShift2);
		tempPreset.m_2.SetFloat("signalShiftQ", tempPreset.p_PictureShift3);
		tempPreset.m_2.SetFloat("gammaCorection", tempPreset.p_Gamma);
		if (tempPreset.f_TapeNoise || tempPreset.f_Granularity || tempPreset.f_LineNoise)
		{
			tempPreset.m_tape_noise.SetFloat("time_", time_);
			ParamSwitch(tempPreset.m_tape_noise, tempPreset.f_Granularity, "VHS_FILMGRAIN_ON");
			tempPreset.m_tape_noise.SetFloat("filmGrainAmount", tempPreset.f_GranularityAmount);
			ParamSwitch(tempPreset.m_tape_noise, tempPreset.f_TapeNoise, "VHS_TAPENOISE_ON");
			tempPreset.m_tape_noise.SetFloat("tapeNoiseTH", tempPreset.f_TapeNoiseTH);
			tempPreset.m_tape_noise.SetFloat("tapeNoiseAmount", tempPreset.f_TapeNoiseAmount);
			tempPreset.m_tape_noise.SetFloat("tapeNoiseSpeed", tempPreset.f_TapeNoiseSpeed);
			ParamSwitch(tempPreset.m_tape_noise, tempPreset.f_LineNoise, "VHS_LINENOISE_ON");
			tempPreset.m_tape_noise.SetFloat("lineNoiseAmount", tempPreset.f_LineNoiseAmount);
			tempPreset.m_tape_noise.SetFloat("lineNoiseSpeed", tempPreset.f_LineNoiseSpeed);
			Graphics.Blit(texTape, texTape, tempPreset.m_tape_noise);
			tempPreset.m_1.SetTexture("_TapeTex", texTape);
			tempPreset.m_1.SetFloat("tapeNoiseAmount", tempPreset.f_TapeNoiseAmount);
		}
		Graphics.Blit(myRenderTexture, texPass12, tempPreset.m_1);
		if (!tempPreset.a_Artefacts)
		{
			Graphics.Blit(texPass12, myRenderTexture, tempPreset.m_2);
		}
		else
		{
			Graphics.Blit(texPass12, texPass23, tempPreset.m_2);
			tempPreset.m_3.SetTexture("_LastTex", texLast);
			tempPreset.m_3.SetTexture("_FeedbackTex", texFeedback);
			tempPreset.m_3.SetFloat("feedbackThresh", tempPreset.a_ArtefactsThreshold);
			tempPreset.m_3.SetFloat("feedbackAmount", tempPreset.a_ArtefactsAmount);
			tempPreset.m_3.SetFloat("feedbackFade", tempPreset.a_ArtefactsFadeAmount);
			tempPreset.m_3.SetColor("feedbackColor", tempPreset.a_ArtefactsColor);
			Graphics.Blit(texPass23, texFeedback2, tempPreset.m_3);
			Graphics.Blit(texFeedback2, texFeedback);
			tempPreset.m_4.SetFloat("feedbackAmp", 1f);
			tempPreset.m_4.SetTexture("_FeedbackTex", texFeedback);
			Graphics.Blit(texPass23, texLast, tempPreset.m_4);
			if (!tempPreset.a_ArtefactsDebug)
			{
				Graphics.Blit(texLast, myRenderTexture);
			}
			else
			{
				Graphics.Blit(texFeedback, myRenderTexture);
			}
		}
		Graphics.Blit((Texture)myRenderTexture, (RenderTexture)null);
		RenderTexture.ReleaseTemporary(myRenderTexture);
	}

	private void ParamSwitch(Material mat, bool paramValue, string paramName)
	{
		if (paramValue)
		{
			mat.EnableKeyword(paramName);
		}
		else
		{
			mat.DisableKeyword(paramName);
		}
	}

	private void Curves()
	{
		if (texCurves == null)
		{
			texCurves = new Texture2D(max_curve_length, 1, TextureFormat.RGBA32, mipChain: false);
		}
		curvesOffest[0] = 0f;
		curvesOffest[1] = 0f;
		curvesOffest[2] = 0f;
		float num = 0f;
		for (int i = 0; i < tempPreset.b_BleedLength; i++)
		{
			num = (float)i / (float)tempPreset.b_BleedLength;
			curvesData[i, 0] = tempPreset.b_BleedCurve1.Evaluate(num);
			curvesData[i, 1] = tempPreset.b_BleedCurve2.Evaluate(num);
			curvesData[i, 2] = tempPreset.b_BleedCurve3.Evaluate(num);
			if (tempPreset.b_BleedCurveSync)
			{
				curvesData[i, 2] = curvesData[i, 1];
			}
			if (curvesOffest[0] > curvesData[i, 0])
			{
				curvesOffest[0] = curvesData[i, 0];
			}
			if (curvesOffest[1] > curvesData[i, 1])
			{
				curvesOffest[1] = curvesData[i, 1];
			}
			if (curvesOffest[2] > curvesData[i, 2])
			{
				curvesOffest[2] = curvesData[i, 2];
			}
		}
		curvesOffest[0] = Mathf.Abs(curvesOffest[0]);
		curvesOffest[1] = Mathf.Abs(curvesOffest[1]);
		curvesOffest[2] = Mathf.Abs(curvesOffest[2]);
		for (int j = 0; j < tempPreset.b_BleedLength; j++)
		{
			curvesData[j, 0] += curvesOffest[0];
			curvesData[j, 1] += curvesOffest[1];
			curvesData[j, 2] += curvesOffest[2];
			texCurves.SetPixel(-2 + tempPreset.b_BleedLength - j, 0, new Color(curvesData[j, 0], curvesData[j, 1], curvesData[j, 2]));
		}
		texCurves.Apply();
	}

	private RenderTexture CreateNewTexture(RenderTexture texture, RenderTexture scrT, HideFlags flags)
	{
		Object.DestroyImmediate(texture);
		texture = new RenderTexture(scrT.width, scrT.height, 0)
		{
			hideFlags = flags,
			filterMode = FilterMode.Point
		};
		return texture;
	}

	private RenderTexture CreateNewTexture(RenderTexture texture, RenderTexture scrT)
	{
		Object.DestroyImmediate(texture);
		texture = new RenderTexture(scrT.width, scrT.height, scrT.depth)
		{
			filterMode = FilterMode.Point
		};
		return texture;
	}
}
