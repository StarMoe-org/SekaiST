using System;
using CP;
using CriWare;
using Cysharp.Threading.Tasks;
using Sekai.Movie;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai
{
	public class UIMovieTexture : UIMovieTextureBase
	{
		private global::UnityEngine.UI.Graphic targetGraphic;

		public global::UnityEngine.UI.Graphic TargetGraphic => targetGraphic;

		public override global::UnityEngine.Texture Texture => targetGraphic.mainTexture;

		public override global::UnityEngine.Material Material => manaMovieController.material;

		public global::UnityEngine.RectTransform RectTransform => targetGraphic.rectTransform;

		private new void Awake()
		{
			CurrentStatus = Status.None;
		}

		public override void Initialize()
		{
			if (targetGraphic == null)
			{
				targetGraphic = gameObject.GetComponent<global::UnityEngine.UI.Graphic>();
				if (targetGraphic == null)
				{
					targetGraphic = gameObject.AddComponent<global::Sekai.UI.CustomRawImage>();
				}
			}
		}

		public override async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult> Load(string assetBundleName)
		{
			Initialize();
			targetGraphic.gameObject.SetActive(value: true);
			CurrentStatus = Status.Loading;
			base.assetBundleName = AssetBundleNames.GetMovieAssetBundleName(assetBundleName, global::Sekai.Movie.MovieType.Free);
			global::Sekai.Movie.MovieLoadResult movieLoadResult;
			try
			{
				movieLoadResult = await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.PreLoad(assetBundleName, AcquireMovieRenderTarget());
				if (!(this == null))
				{
					if (movieLoadResult != global::Sekai.Movie.MovieLoadResult.Success)
					{
						global::UnityEngine.UI.Graphic graphic = targetGraphic;
						CurrentStatus = Status.None;
						graphic.gameObject.SetActive(value: false);
						global::CP.LogUtility.LogError($"UIMovieTexture.Load : ロードに失敗しました。 ab={assetBundleName}, result={movieLoadResult}, id={GetInstanceID()}");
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
								global::CriWare.CriManaMovieController criManaMovieController = manaMovieController;
								targetGraphic.material = criManaMovieController.material;
								goto IL_086b;
							}
							CurrentStatus = Status.None;
							global::CP.LogUtility.LogError($"UIMovieTexture.Load : CriManaMovieController が取得できませんでした。 ab={assetBundleName}, id={GetInstanceID()}");
							await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Free(assetBundleName, MovieRenderTarget);
							if (this != null && targetGraphic != null)
							{
								targetGraphic.gameObject.SetActive(value: false);
							}
						}
						else
						{
							CurrentStatus = Status.None;
							global::CP.LogUtility.LogError($"UIMovieTexture.Load : 再生準備が完了しなかったため失敗として扱います。 ab={assetBundleName}, id={GetInstanceID()}");
							await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.Free(assetBundleName, MovieRenderTarget);
							if (this != null && targetGraphic != null)
							{
								targetGraphic.gameObject.SetActive(value: false);
							}
						}
						goto IL_088e;
					}
				}
			}
			catch (global::System.Exception ex)
			{
				if (ex is object)
				{
					CurrentStatus = Status.None;
					if (this != null && targetGraphic != null)
					{
						targetGraphic.gameObject.SetActive(value: false);
					}
					throw;
				}
				throw ex;
			}
			movieLoadResult = global::Sekai.Movie.MovieLoadResult.Aborted;
			return movieLoadResult;
			IL_086b:
			CurrentStatus = Status.Ready;
			movieLoadResult = global::Sekai.Movie.MovieLoadResult.Success;
			return movieLoadResult;
			IL_088e:
			movieLoadResult = global::Sekai.Movie.MovieLoadResult.Failed;
			return movieLoadResult;
		}

		public override async global::Cysharp.Threading.Tasks.UniTask Unload()
		{
			await base.Unload();
		}
	}
}
