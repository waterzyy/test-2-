using UnityEngine;

[ExecuteInEditMode]
[ImageEffectAllowedInSceneView]
public class PixelNostalgia : MonoBehaviour
{
	private Material pixelNostalgiaMaterial;

	private Texture2D[] bayerTextures = new Texture2D[4];

	private Texture asciiLUT;

	public int bayerIndex = 3;

	private RenderTexture pixelatedTexture;

	public Vector2Int windowSize = new Vector2Int(256, 240);

	[Range(1f, 8f)]
	public int rBitDepth = 8;

	[Range(1f, 8f)]
	public int gBitDepth = 8;

	[Range(1f, 8f)]
	public int bBitDepth = 8;

	private readonly int[,] dithers = new int[4, 64]
	{
		{
			0, 2, 3, 1, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0
		},
		{
			0, 7, 3, 6, 5, 2, 4, 1, 8, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0
		},
		{
			0, 8, 2, 10, 12, 4, 14, 6, 3, 11,
			1, 9, 15, 7, 13, 5, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0
		},
		{
			0, 48, 12, 60, 3, 51, 15, 63, 32, 16,
			44, 28, 35, 19, 47, 31, 8, 56, 4, 52,
			11, 59, 7, 55, 40, 24, 36, 20, 43, 27,
			39, 23, 2, 50, 14, 62, 1, 49, 13, 61,
			34, 18, 47, 30, 33, 17, 45, 29, 10, 58,
			6, 54, 9, 57, 5, 53, 42, 26, 38, 22,
			41, 25, 37, 21
		}
	};

	[SerializeField]
	private int autoSelectSeparation;

	[Range(1f, 4096f)]
	public int ditherSeparation = 256;

	public bool doDithering = true;

	public bool matchCameraSize = true;

	public bool doAscii;

	public bool doCRT;

	public float scalarSize = 0.25f;

	[SerializeField]
	private bool disableInScene;

	[SerializeField]
	private Vector2Int customWindowSize = new Vector2Int(256, 240);

	[SerializeField]
	private int selectedSizeOption = 3;

	[SerializeField]
	private int selectedBitDepthOption;

	public void RecreateTexture()
	{
		pixelatedTexture = new RenderTexture(Mathf.Max(1, windowSize.x), Mathf.Max(1, windowSize.y), 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
		pixelatedTexture.filterMode = FilterMode.Point;
	}

	private void CreateMaterial()
	{
		Shader shader = Shader.Find("Hidden/PixelNostalgia");
		pixelNostalgiaMaterial = new Material(shader);
	}

	private void OnEnable()
	{
		if (pixelNostalgiaMaterial == null)
		{
			CreateMaterial();
		}
		if (!pixelatedTexture)
		{
			RecreateTexture();
		}
		if (asciiLUT == null)
		{
			asciiLUT = Resources.Load<Texture>("ascii-lut-gradient");
			asciiLUT.filterMode = FilterMode.Point;
		}
		for (int i = 0; i < 4; i++)
		{
			if (!(bayerTextures[i] == null))
			{
				continue;
			}
			int num = i switch
			{
				2 => 4, 
				1 => 3, 
				0 => 2, 
				_ => 8, 
			};
			bayerTextures[i] = new Texture2D(num, num, TextureFormat.RGBA32, mipChain: false);
			bayerTextures[i].filterMode = FilterMode.Point;
			bayerTextures[i].wrapMode = TextureWrapMode.Repeat;
			byte[] array = new byte[num * num * 4];
			for (int j = 0; j < num; j++)
			{
				for (int k = 0; k < num; k++)
				{
					array[(j + k * num) * 4 + 3] = (array[(j + k * num) * 4 + 2] = (array[(j + k * num) * 4 + 1] = (array[(j + k * num) * 4] = (byte)((float)dithers[i, j + k * num] / (float)(num * num - 1) * 255f % 256f))));
				}
			}
			bayerTextures[i].LoadRawTextureData(array);
			bayerTextures[i].Apply();
		}
	}

	private void OnValidate()
	{
		RecreateTexture();
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (Camera.current.name == "SceneCamera" && disableInScene)
		{
			Graphics.Blit(source, destination);
			return;
		}
		if (pixelNostalgiaMaterial == null)
		{
			CreateMaterial();
		}
		Vector3 vector = new Vector3
		{
			x = 256f / Mathf.Pow(2f, rBitDepth),
			y = 256f / Mathf.Pow(2f, gBitDepth),
			z = 256f / Mathf.Pow(2f, bBitDepth)
		};
		pixelNostalgiaMaterial.SetVector("bitsPerChannel", vector);
		pixelNostalgiaMaterial.SetTexture("orderedBayer", bayerTextures[bayerIndex]);
		pixelNostalgiaMaterial.SetInt("levels", ditherSeparation);
		int num = ((bayerIndex == 0) ? 2 : ((bayerIndex == 1) ? 3 : ((bayerIndex == 2) ? 4 : 8)));
		RenderTexture temporary = RenderTexture.GetTemporary(Camera.current.pixelWidth, Camera.current.pixelHeight, 0);
		if (matchCameraSize)
		{
			RenderTexture temporary2 = RenderTexture.GetTemporary((int)((float)Camera.current.pixelWidth * scalarSize), (int)((float)Camera.current.pixelHeight * scalarSize), 0);
			temporary2.filterMode = FilterMode.Point;
			pixelNostalgiaMaterial.SetVector("screenSize", new Vector3(temporary2.width, temporary2.height, num));
			Graphics.Blit(source, temporary2, pixelNostalgiaMaterial, (!doDithering) ? 1 : 0);
			Graphics.Blit(temporary2, temporary);
			RenderTexture.ReleaseTemporary(temporary2);
		}
		else
		{
			pixelNostalgiaMaterial.SetVector("screenSize", new Vector3(windowSize.x, windowSize.y, num));
			Graphics.Blit(source, pixelatedTexture, pixelNostalgiaMaterial, (!doDithering) ? 1 : 0);
			Graphics.Blit(pixelatedTexture, temporary);
		}
		if (doAscii)
		{
			pixelNostalgiaMaterial.SetTexture("ascii", asciiLUT);
			RenderTexture temporary3 = RenderTexture.GetTemporary(Camera.current.pixelWidth, Camera.current.pixelHeight, 0);
			Graphics.Blit(temporary, temporary3, pixelNostalgiaMaterial, 2);
			Graphics.Blit(temporary3, destination);
			RenderTexture.ReleaseTemporary(temporary3);
		}
		else if (doCRT)
		{
			RenderTexture temporary4 = RenderTexture.GetTemporary(Camera.current.pixelWidth, Camera.current.pixelHeight, 0);
			Graphics.Blit(temporary, temporary4, pixelNostalgiaMaterial, 3);
			Graphics.Blit(temporary4, destination);
			RenderTexture.ReleaseTemporary(temporary4);
		}
		else
		{
			Graphics.Blit(temporary, destination);
		}
		RenderTexture.ReleaseTemporary(temporary);
	}
}
