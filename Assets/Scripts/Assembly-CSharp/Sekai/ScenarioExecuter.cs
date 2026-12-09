using System.Collections;
using UnityEngine;

namespace Sekai
{
	public class ScenarioExecuter : global::UnityEngine.MonoBehaviour
	{
		private void Awake()
		{
			global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}

		public void Execute(global::System.Collections.IEnumerator func)
		{
			StartCoroutine(func);
		}

		public global::System.Collections.IEnumerator InternalProcess(global::System.Collections.IEnumerator func)
		{
			yield return func;
		}

		private void OnDestroy()
		{
			StopAllCoroutines();
		}
	}
}
