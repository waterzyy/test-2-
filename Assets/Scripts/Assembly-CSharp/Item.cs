using UnityEngine;

public class Item : MonoBehaviour
{
	public ItemData ItemData;

	public int Amount;

	public string AmountUi;

	public bool isEquipped;

	public virtual void Use()
	{
	}

	public virtual void Start()
	{
		if (ItemData.isType != ItemData.Type.Puzzle && Amount > 0)
		{
			AmountUi = Amount.ToString();
		}
	}
}
