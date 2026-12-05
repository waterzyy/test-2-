using Humanoid;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace NodeCanvasTasks
{
	[Name("Check if motor is Moving Forward (Navigating)", 0)]
	[Category("+ Ai")]
	public class AgentMovingForwardCheck : ConditionTask<Motor2dModular>
	{
		protected override string info => $"Is <b>{base.agentInfo}</b> moving Forward?";

		protected override bool OnCheck()
		{
			if (base.agent.ForwardAmount > 0f)
			{
				return true;
			}
			return false;
		}
	}
}
