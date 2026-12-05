using NodeCanvas.Framework;
using ParadoxNotion;
using ParadoxNotion.Design;
using Rewired;

namespace NodeCanvas.Tasks.Conditions
{
	[Category("Input")]
	public class RewiredCheckButton : ConditionTask
	{
		public PressTypes pressType;

		public string ButtonName;

		private Player rewireInput;

		protected override string info => pressType.ToString() + " " + ButtonName;

		protected override bool OnCheck()
		{
			rewireInput = ReInput.players.GetPlayer(0);
			if (pressType == PressTypes.Down)
			{
				return rewireInput.GetButtonDown(ButtonName);
			}
			if (pressType == PressTypes.Up)
			{
				return rewireInput.GetButtonUp(ButtonName);
			}
			if (pressType == PressTypes.Pressed)
			{
				return rewireInput.GetButton(ButtonName);
			}
			return false;
		}
	}
}
