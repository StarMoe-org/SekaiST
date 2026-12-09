using System;
using CP;
using CriWare;
using CriWare.CriMana;
using Cysharp.Threading.Tasks;
using Sekai.Movie;
using UnityEngine;

namespace Sekai
{
	public class UIMovieTextureBase : global::UnityEngine.MonoBehaviour
	{
		public enum Status
		{
			None,
			Loading,
			Ready,
			Play,
			Pause,
			Stopping
		}

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.MeshRenderer renderer;

		protected string assetBundleName;

		protected global::CriWare.CriManaMovieController manaMovieController;

		private global::UnityEngine.GameObject registeredRenderTarget;

		protected global::CriWare.CriMana.MovieInfo movieInfo;

		private Status status;

		protected global::UnityEngine.GameObject MovieRenderTarget
		{
			get
			{
				global::UnityEngine.GameObject gameObject = registeredRenderTarget;
				if (gameObject is null)
				{
					if (renderer == null)
					{
						return null;
					}
					return renderer.gameObject;
				}
				return gameObject;
			}
		}

		public Status CurrentStatus
		{
			get
			{
				return status;
			}
			protected set
			{
				status = value;
			}
		}

		public virtual global::UnityEngine.Texture Texture => null;

		public virtual global::UnityEngine.Material Material => null;

		public global::CriWare.CriMana.MovieInfo MovieInfo => global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.GetMovieInfo(assetBundleName);

		public global::CriWare.CriMana.FrameInfo FrameInfo => global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.GetFrameInfo(assetBundleName);

		public float CurrentTime
		{
			get
			{
				global::CriWare.CriMana.FrameInfo frameInfo = FrameInfo;
				if (frameInfo != null)
				{
					return (float)(double)frameInfo.time / (float)(double)frameInfo.tunit;
				}
				return 0f;
			}
		}

		public float Framerate
		{
			get
			{
				global::CriWare.CriMana.MovieInfo movieInfo = global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.GetMovieInfo(assetBundleName);
				if (movieInfo != null)
				{
					uint framerateN = movieInfo.framerateN;
					uint framerateD = movieInfo.framerateD;
					uint num = framerateN;
					uint num2 = framerateD;
					uint num3 = num;
					return (num2 != 0) ? (num3 / num2) : 0u;
				}
				return 0f;
			}
		}

		public float TotalTime
		{
			get
			{
				global::CriWare.CriMana.MovieInfo movieInfo = global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.GetMovieInfo(assetBundleName);
				if (movieInfo != null)
				{
					return (float)movieInfo.totalFrames / Framerate;
				}
				return 0f;
			}
		}

		protected global::UnityEngine.GameObject AcquireMovieRenderTarget()
		{
			registeredRenderTarget = ((!(renderer == null)) ? renderer.gameObject : null);
			return registeredRenderTarget;
		}

		protected global::CriWare.CriManaMovieController GetMovieControllerFromRenderTarget()
		{
			global::UnityEngine.GameObject movieRenderTarget = MovieRenderTarget;
			if (movieRenderTarget == null)
			{
				return null;
			}
			if (manaMovieController != null)
			{
				if ((object)manaMovieController.gameObject != movieRenderTarget)
				{
					return movieRenderTarget.GetComponent<global::CriWare.CriManaMovieController>();
				}
				return manaMovieController;
			}
			return movieRenderTarget.GetComponent<global::CriWare.CriManaMovieController>();
		}

		protected virtual void Awake()
		{
			status = Status.None;
		}

		public virtual void Initialize()
		{
		}

		public virtual async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult> Load(string assetBundleName)
		{
			Initialize();
			status = Status.Loading;
			this.assetBundleName = AssetBundleNames.GetMovieAssetBundleName(assetBundleName, global::Sekai.Movie.MovieType.Free);
			global::Sekai.Movie.MovieLoadResult movieLoadResult;
			try
			{
				movieLoadResult = await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.PreLoad(assetBundleName, AcquireMovieRenderTarget());
				if (!(this == null))
				{
					if (movieLoadResult != global::Sekai.Movie.MovieLoadResult.Success)
					{
						status = Status.None;
						global::CP.LogUtility.LogError($"UIMovieTextureBase.Load : ロードに失敗しました。 ab={assetBundleName}, result={movieLoadResult}, id={GetInstanceID()}");
						return movieLoadResult;
					}
					bool flag = await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Prepare(assetBundleName);
					if (!(this == null))
					{
						if (flag)
						{
							manaMovieController = GetMovieControllerFromRenderTarget();
							if (!(manaMovieController == null))
							{
								goto IL_0658;
							}
							status = Status.None;
							global::CP.LogUtility.LogError($"UIMovieTextureBase.Load : CriManaMovieController が取得できませんでした。 ab={assetBundleName}, id={GetInstanceID()}");
							await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Free(assetBundleName, MovieRenderTarget);
						}
						else
						{
							status = Status.None;
							global::CP.LogUtility.LogError($"UIMovieTextureBase.Load : 再生準備が完了しなかったため失敗として扱います。 ab={assetBundleName}, id={GetInstanceID()}");
							await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Free(assetBundleName, MovieRenderTarget);
						}
						goto IL_0675;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is object)
				{
					status = Status.None;
					throw;
				}
				throw ex;
			}
			movieLoadResult = global::Sekai.Movie.MovieLoadResult.Aborted;
			return movieLoadResult;
			IL_0658:
			status = Status.Ready;
			movieLoadResult = global::Sekai.Movie.MovieLoadResult.Success;
			return movieLoadResult;
			IL_0675:
			movieLoadResult = global::Sekai.Movie.MovieLoadResult.Failed;
			return movieLoadResult;
		}

		public virtual async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult> LoadFromBuildData(string assetBundleName, AssetBundleLoader loader, global::Sekai.Movie.MovieBundleBuildData buildData)
		{
			Initialize();
			status = Status.Loading;
			this.assetBundleName = assetBundleName;
			global::Sekai.Movie.MovieLoadResult movieLoadResult;
			try
			{
				movieLoadResult = await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.PreLoadFromBuildData(assetBundleName, loader, buildData, AcquireMovieRenderTarget());
				if (!(this == null))
				{
					if (movieLoadResult != global::Sekai.Movie.MovieLoadResult.Success)
					{
						status = Status.None;
						global::CP.LogUtility.LogError($"UIMovieTextureBase.LoadFromBuildData : ロードに失敗しました。 ab={assetBundleName}, result={movieLoadResult}, id={GetInstanceID()}");
						return movieLoadResult;
					}
					bool flag = await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Prepare(assetBundleName);
					if (!(this == null))
					{
						if (flag)
						{
							manaMovieController = GetMovieControllerFromRenderTarget();
							if (!(manaMovieController == null))
							{
								goto IL_0662;
							}
							status = Status.None;
							global::CP.LogUtility.LogError($"UIMovieTextureBase.LoadFromBuildData : CriManaMovieController が取得できませんでした。 ab={assetBundleName}, id={GetInstanceID()}");
							await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Free(assetBundleName, MovieRenderTarget);
						}
						else
						{
							status = Status.None;
							global::CP.LogUtility.LogError($"UIMovieTextureBase.LoadFromBuildData : 再生準備が完了しなかったため失敗として扱います。 ab={assetBundleName}, id={GetInstanceID()}");
							await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Free(assetBundleName, MovieRenderTarget);
						}
						goto IL_067f;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is object)
				{
					status = Status.None;
					throw;
				}
				throw ex;
			}
			movieLoadResult = global::Sekai.Movie.MovieLoadResult.Aborted;
			return movieLoadResult;
			IL_0662:
			status = Status.Ready;
			movieLoadResult = global::Sekai.Movie.MovieLoadResult.Success;
			return movieLoadResult;
			IL_067f:
			movieLoadResult = global::Sekai.Movie.MovieLoadResult.Failed;
			return movieLoadResult;
		}

		public virtual async global::Cysharp.Threading.Tasks.UniTask Play(int startFrame, bool isLoop, global::System.Action onFinished = null)
		{
			if (startFrame >= 1)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.SetSeekPosition(assetBundleName, startFrame);
			}
			status = Status.Play;
			global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Play(assetBundleName, isLoop);
			await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.WaitEnd(assetBundleName);
			status = Status.Ready;
			onFinished?.Invoke();
		}

		public virtual async global::Cysharp.Threading.Tasks.UniTask Stop()
		{
			status = Status.Stopping;
			await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Stop(assetBundleName);
			status = Status.Ready;
		}

		public virtual void Pause()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Pause(assetBundleName);
			status = Status.Pause;
		}

		public virtual void Resume()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Resume(assetBundleName);
			status = Status.Play;
		}

		public virtual async global::Cysharp.Threading.Tasks.UniTask Unload()
		{
			await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Free(assetBundleName, MovieRenderTarget);
			registeredRenderTarget = null;
			status = Status.None;
		}

		public bool IsMoviePreloaded()
		{
			return global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.IsMoviePreloaded(assetBundleName);
		}
	}
}
