using DG.Tweening;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.Tasks.Actions
{
	[Category("Tween")]
	[Icon("DOTTween", true, "")]
	public class TweenKill : ActionTask<Transform>
	{
		protected override string info => string.Format($"Kill Tween <b>{base.agentInfo}</b>");

		protected override void OnExecute()
		{
			base.agent.DOKill();
			EndAction();
		}
	}
}
