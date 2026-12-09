using System;
using Beebyte.Obfuscator;
using CP;
using UnityEngine;
using UnityEngine.Playables;

namespace Sekai
{
	[global::Beebyte.Obfuscator.SkipAttribute]
	public class ScenarioEffector : CommandAnimator
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Playables.PlayableDirector timelineDirector;

		[global::UnityEngine.SerializeField]
		private bool unloadResourceOnDestroy;

		private ResourceContainer resourceContainer;

		public global::System.Action<global::Sekai.ScenarioEffector> OnStop;

		public global::System.Action<global::Sekai.ScenarioEffector> OnDestroy;

		private ScenarioSnippet snippet;

		private ScenarioSnippetSpecialEffect snippetSpecialEffect;

		public string AssetBundleName { get; private set; }

		public ScenarioSnippet Snippet => snippet;

		public ScenarioSnippetSpecialEffect SnippetSpecialEffect => snippetSpecialEffect;

		public void Setup(ScenarioSnippet snippet, ScenarioSnippetSpecialEffect snippetSpecialEffect, string assetBundleName)
		{
			this.snippet = snippet;
			this.snippetSpecialEffect = snippetSpecialEffect;
			AssetBundleName = assetBundleName;
		}

		protected override void Awake()
		{
			base.Awake();
			if (resourceContainer == null)
			{
				resourceContainer = GetComponent<ResourceContainer>();
			}
		}

		public override void Play()
		{
			if (timelineDirector != null)
			{
				if (finishBehaviour == FinishBehaviour.AutoStop)
				{
					timelineDirector.stopped += OnTimelineFinished;
				}
				timelineDirector.Play();
				state = State.Play;
			}
			else
			{
				base.Play();
			}
		}

		private void OnTimelineFinished(global::UnityEngine.Playables.PlayableDirector director)
		{
			if (gameObject != null)
			{
				Stop();
			}
		}

		public override void Stop()
		{
			if (timelineDirector != null)
			{
				timelineDirector.Stop();
			}
			base.Stop();
			global::CP.SystemUtility.SafeCallback(OnStop, this);
		}

		public override void ForceStop()
		{
			base.ForceStop();
			global::CP.SystemUtility.SafeCallback(OnStop, this);
		}

		protected override void DestroyMySelf()
		{
			global::CP.SystemUtility.SafeCallback(OnDestroy, this);
			if (unloadResourceOnDestroy)
			{
				if (!(resourceContainer != null))
				{
					UnityEngine.Object.Destroy(gameObject);
					return;
				}
				resourceContainer.Unload();
			}
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
