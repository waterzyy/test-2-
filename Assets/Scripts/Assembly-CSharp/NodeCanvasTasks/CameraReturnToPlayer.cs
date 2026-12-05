using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace NodeCanvasTasks
{
	[Name("Camera Return To Player", 0)]
	[Category("+ Player")]
	public class CameraReturnToPlayer : ActionTask
	{
		protected override void OnExecute()
		{
			if (Message.CameraReturnToPlayerEvent != null)
			{
				Message.CameraReturnToPlayerEvent();
			}
			EndAction();
		}
	}
}
