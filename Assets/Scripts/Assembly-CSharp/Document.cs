using System;
using UnityEngine;

public class Document : MonoBehaviour
{
	[Serializable]
	public class Page
	{
		[TextArea(3, 10)]
		public string Text;

		public Texture2D Image;
	}

	public string Name;

	public Sprite Icon;

	public Page[] Pages = new Page[1];
}
