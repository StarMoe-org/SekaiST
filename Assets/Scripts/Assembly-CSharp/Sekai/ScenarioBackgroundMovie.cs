using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sekai.Movie;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScenarioBackgroundMovie : global::UnityEngine.MonoBehaviour
	{
		public enum DrawType
		{
			Normal,
			RenderTexture
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		internal sealed class _003C_003Ec__DisplayClass32_0
		{
			public ScenarioBackgroundMovie _003C_003E4__this;

			public float deadline;

			public bool isTimeout;

			internal bool _003CWaitFirstFrameAvailable_003Eb__0()
			{
				if (!_003C_003E4__this.IsAbandoned())
				{
					if (_003C_003E4__this.movieTexture.FrameInfo != null)
					{
						return true;
					}
					if (!(global::UnityEngine.Time.realtimeSinceStartup >= deadline))
					{
						return false;
					}
					isTimeout = true;
					return true;
				}
				return true;
			}
		}

		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec__DisplayClass38_0
		{
			public ScenarioBackgroundMovie _003C_003E4__this;

			public float deadline;

			internal bool _003CDeferredReleaseAndDestroyAsync_003Eb__0()
			{
				if (_003C_003E4__this.movieTexture != null)
				{
					if (_003C_003E4__this.movieTexture.CurrentStatus != UIMovieTextureBase.Status.Loading)
					{
						return false;
					}
					return global::UnityEngine.Time.realtimeSinceStartup < deadline;
				}
				return false;
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CDeferredReleaseAndDestroyAsync_003Ed__38 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public ScenarioBackgroundMovie _003C_003E4__this;

			internal UIMovieTextureBase _003Cmt_003E5__2;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__1;

			internal global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter _003C_003Eu__2;

			public void MoveNext()
			{
				global::System.Exception ex = default;
				int num2;
				try
				{
					int num = _003C_003E1__state;
					ScenarioBackgroundMovie scenarioBackgroundMovie = _003C_003E4__this;
					_003C_003Ec__DisplayClass38_0 obj;
					if ((uint)num >= 4u)
					{
						obj = new _003C_003Ec__DisplayClass38_0();
						obj._003C_003E4__this = _003C_003E4__this;
					}
					else
					{
						obj = null;
					}
					bool flag;
					bool flag2 = default;
					global::System.Exception ex4;
					try
					{
						if ((uint)(num + -1) < 2u)
						{
							flag = (uint)num >> 31 != 0;
							goto IL_05c8;
						}
						global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter;
						global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter2;
						if (num == 0)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							_003C_003E1__state = -1;
							num = -1;
							flag = true;
						}
						else
						{
							if (num == 3)
							{
								awaiter2 = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								_003C_003E1__state = -1;
								flag = true;
								goto IL_05ad;
							}
							flag2 = (uint)num >> 31 != 0;
							float realtimeSinceStartup = global::UnityEngine.Time.realtimeSinceStartup;
							flag2 = (uint)num >> 31 != 0;
							obj.deadline = realtimeSinceStartup + 30f;
							flag2 = (uint)num >> 31 != 0;
							global::System.Func<bool> predicate = obj._003CDeferredReleaseAndDestroyAsync_003Eb__0;
							flag2 = (uint)num >> 31 != 0;
							flag2 = (uint)num >> 31 != 0;
							global::Cysharp.Threading.Tasks.UniTask task = global::Cysharp.Threading.Tasks.UniTask.WaitWhile(predicate);
							flag2 = (uint)num >> 31 != 0;
							if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter3 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
								flag = (uint)num >> 31 != 0;
								awaiter = awaiter3;
								goto IL_03a3;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							flag2 = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task);
							flag2 = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
							goto end_IL_008d;
						}
						IL_03a3:
						flag2 = flag;
						awaiter.GetResult();
						flag2 = flag;
						_003Cmt_003E5__2 = scenarioBackgroundMovie.movieTexture;
						flag2 = flag;
						UIMovieTextureBase uIMovieTextureBase = _003Cmt_003E5__2;
						flag2 = flag;
						if (uIMovieTextureBase != null)
						{
							UIMovieTextureBase uIMovieTextureBase2 = _003Cmt_003E5__2;
							flag2 = flag;
							if (uIMovieTextureBase2.CurrentStatus == UIMovieTextureBase.Status.Loading)
							{
								flag2 = flag;
								scenarioBackgroundMovie.isReleased = true;
								scenarioBackgroundMovie.isStopUnloadRunning = true;
								goto IL_05c8;
							}
						}
						flag2 = flag;
						scenarioBackgroundMovie.isReleasePending = false;
						flag2 = flag;
						global::Cysharp.Threading.Tasks.UniTask<bool> task2 = scenarioBackgroundMovie.Release();
						flag2 = flag;
						flag2 = flag;
						if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
						{
							awaiter2 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task2);
							goto IL_05ad;
						}
						_003C_003E1__state = 3;
						_003C_003Eu__2 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task2);
						flag2 = false;
						global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter5 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task2);
						flag2 = false;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter5, ref this);
						goto end_IL_008d;
						IL_09e3:
						if (flag)
						{
							flag2 = flag;
							scenarioBackgroundMovie.isStopUnloadRunning = false;
						}
						if (ex == null)
						{
							if (num2 != 16)
							{
								ex4 = null;
								goto IL_0b14;
							}
						}
						else
						{
							flag2 = flag;
							throw ex;
						}
						IL_0a6a:
						_003Cmt_003E5__2 = null;
						flag2 = flag;
						ex4 = null;
						num2 = 18;
						goto IL_0b14;
						IL_09cf:
						ex = null;
						num2 = 16;
						goto IL_09e3;
						IL_05ad:
						flag2 = flag;
						bool result = awaiter2.GetResult();
						goto IL_0a6a;
						IL_05c8:
						try
						{
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter6;
							if (num == 1)
							{
								awaiter6 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								_003C_003E1__state = -1;
								flag = true;
								goto IL_0753;
							}
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter7;
							if (num == 2)
							{
								awaiter7 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								_003C_003E1__state = -1;
								flag = true;
							}
							else
							{
								global::Cysharp.Threading.Tasks.UniTask task3 = _003Cmt_003E5__2.Stop();
								if (task3.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
								{
									awaiter6 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
									goto IL_0753;
								}
								_003C_003E1__state = 1;
								_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
								flag = false;
								global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter8 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
								flag = false;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter8, ref this);
								goto end_IL_05c8;
							}
							IL_0852:
							awaiter7.GetResult();
							scenarioBackgroundMovie.movieTexture = null;
							goto IL_09cf;
							IL_0753:
							awaiter6.GetResult();
							global::Cysharp.Threading.Tasks.UniTask task4 = _003Cmt_003E5__2.Unload();
							if (task4.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								awaiter7 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task4);
								goto IL_0852;
							}
							_003C_003E1__state = 2;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task4);
							flag = false;
							global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter9 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task4);
							flag = false;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter9, ref this);
							end_IL_05c8:;
						}
						catch (global::System.Exception arg)
						{
							try
							{
								bool isLoop = scenarioBackgroundMovie.isLoop;
								string movieAssetBundleName = scenarioBackgroundMovie.movieAssetBundleName;
								scenarioBackgroundMovie.isReleased = false;
								global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"特殊背景動画の強制解放に失敗: ab={movieAssetBundleName}, isLoop={isLoop}, {arg}");
							}
							catch (global::System.Exception ex2)
							{
								ex = ex2;
								num2 = 0;
								goto IL_09e3;
							}
							goto IL_09cf;
						}
						flag = false;
						ex = null;
						num2 = 8;
						goto IL_09e3;
						end_IL_008d:;
					}
					catch (global::System.Exception ex3)
					{
						ex4 = ex3;
						flag = flag2;
						num2 = 0;
						goto IL_0b14;
					}
					flag = false;
					ex4 = null;
					num2 = 8;
					IL_0b14:
					if (flag)
					{
						scenarioBackgroundMovie.isReleasePending = false;
						if (scenarioBackgroundMovie.selfDestructTarget != null)
						{
							UnityEngine.Object.Destroy(scenarioBackgroundMovie.selfDestructTarget);
						}
						scenarioBackgroundMovie.selfDestructTarget = null;
					}
					if (ex4 != null)
					{
						throw ex4;
					}
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				if (num2 == 18)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetResult();
				}
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CLoadWithRetry_003Ed__26 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<global::Sekai.Movie.MovieLoadResult> _003C_003Et__builder;

			public ScenarioBackgroundMovie _003C_003E4__this;

			internal global::System.Exception _003ClastException_003E5__2;

			internal int _003Cattempt_003E5__3;

			internal global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult>.Awaiter _003C_003Eu__1;

			internal global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter _003C_003Eu__2;

			public void MoveNext()
			{
				int num2 = default;
				int num4 = default;
				global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult>.Awaiter awaiter3 = default;
				int num6 = default;
				global::Sekai.Movie.MovieLoadResult movieLoadResult;
				try
				{
					int num = _003C_003E1__state;
					ScenarioBackgroundMovie scenarioBackgroundMovie = _003C_003E4__this;
					if (num == 0)
					{
						goto IL_00ba;
					}
					global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter;
					num2 = default;
					if (num == 1)
					{
						awaiter = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						_003C_003E1__state = -1;
						num2 = -1;
						goto IL_056f;
					}
					_003ClastException_003E5__2 = null;
					_003Cattempt_003E5__3 = 0;
					int num3 = 0;
					num4 = num;
					IL_05fe:
					if (num3 >= 6)
					{
						goto IL_0642;
					}
					int num5;
					if (num4 != 0)
					{
						num5 = 1;
						goto IL_00fb;
					}
					IL_00ba:
					global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult>.Awaiter awaiter2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					awaiter3 = awaiter2;
					num6 = -1;
					num5 = 0;
					IL_00fb:
					try
					{
						switch (num5)
						{
						default:
							num6 = num6;
							num2 = num6;
							movieLoadResult = awaiter3.GetResult();
							break;
						case 1:
						{
							num2 = num4;
							num2 = num4;
							global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult> task = scenarioBackgroundMovie.Load();
							num2 = num4;
							global::System.TimeSpan timeout = global::System.TimeSpan.FromSeconds(10.0);
							num2 = num4;
							global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult> task2 = task.Timeout(timeout, global::Cysharp.Threading.Tasks.DelayType.UnscaledDeltaTime);
							num2 = num4;
							num2 = num4;
							if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
							{
								global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult>.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult>.Awaiter(in task2);
								num6 = num4;
								awaiter3 = awaiter4;
								goto default;
							}
							_003C_003E1__state = 0;
							_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult>.Awaiter(in task2);
							num2 = 0;
							global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult>.Awaiter awaiter5 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult>.Awaiter(in task2);
							num2 = 0;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter5, ref this);
							return;
						}
						}
					}
					catch (global::System.Exception ex)
					{
						switch ((ex is global::System.OperationCanceledException) ? 9 : ((!(ex is global::System.TimeoutException)) ? 11 : 10))
						{
						case 11:
							_003ClastException_003E5__2 = ex;
							goto IL_0407;
						case 9:
							break;
						default:
							goto IL_099b;
						}
						goto end_IL_0006;
					}
					if (movieLoadResult != global::Sekai.Movie.MovieLoadResult.Success && movieLoadResult != global::Sekai.Movie.MovieLoadResult.Aborted)
					{
						num2 = num6;
						goto IL_0407;
					}
					goto IL_09b9;
					IL_056f:
					if (!awaiter.GetResult() && !scenarioBackgroundMovie.IsAbandoned())
					{
						int num7 = _003Cattempt_003E5__3;
						_003Cattempt_003E5__3 = num7 + 1;
						num3 = num7 + 1;
						num4 = num2;
						goto IL_05fe;
					}
					goto end_IL_0006;
					IL_0642:
					if (_003ClastException_003E5__2 != null)
					{
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"特殊背景動画のロードを例外のためリトライ上限で断念: ab={scenarioBackgroundMovie.movieAssetBundleName}, retryCount={5}, id={scenarioBackgroundMovie.GetInstanceID()}, {_003ClastException_003E5__2}");
					}
					goto IL_099b;
					IL_0407:
					if (!scenarioBackgroundMovie.IsAbandoned())
					{
						if (_003Cattempt_003E5__3 == 5)
						{
							goto IL_0642;
						}
						global::Cysharp.Threading.Tasks.UniTask<bool> task3 = global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.30000001192092896), global::Cysharp.Threading.Tasks.DelayType.UnscaledDeltaTime, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, scenarioBackgroundMovie.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
						if (task3.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
						{
							awaiter = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task3);
							goto IL_056f;
						}
						_003C_003E1__state = 1;
						_003C_003Eu__2 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task3);
						global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter6 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task3);
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter6, ref this);
						return;
					}
					end_IL_0006:;
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003ClastException_003E5__2 = null;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				movieLoadResult = global::Sekai.Movie.MovieLoadResult.Aborted;
				goto IL_09b9;
				IL_099b:
				movieLoadResult = global::Sekai.Movie.MovieLoadResult.Failed;
				IL_09b9:
				_003C_003E1__state = -2;
				_003ClastException_003E5__2 = null;
				_003C_003Et__builder.SetResult(movieLoadResult);
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private struct _003CPlay_003Ed__29 : global::System.Runtime.CompilerServices.IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public ScenarioBackgroundMovie _003C_003E4__this;

			internal bool _003CisFadeDone_003E5__2;

			internal bool _003ChasPendingException_003E5__3;

			internal global::Cysharp.Threading.Tasks.UniTask<bool> _003CplayTask_003E5__4;

			internal global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter _003C_003Eu__1;

			internal global::Cysharp.Threading.Tasks.UniTask.Awaiter _003C_003Eu__2;

			internal global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult>.Awaiter _003C_003Eu__3;

			public void MoveNext()
			{
				int num = _003C_003E1__state;
				ScenarioBackgroundMovie CS_0024_003C_003E8__locals28 = _003C_003E4__this;
				if ((uint)num >= 6u)
				{
					_003CisFadeDone_003E5__2 = false;
					_003ChasPendingException_003E5__3 = false;
				}
				bool flag = default;
				global::System.Exception ex;
				int num2;
				try
				{
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter5;
					global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult>.Awaiter awaiter9;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter7;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter12;
					global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter;
					bool result;
					if ((uint)num <= 5u)
					{
						switch (num)
						{
						case 5:
							break;
						case 4:
							awaiter5 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_0c17;
						case 3:
							awaiter9 = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_0953;
						case 2:
							awaiter7 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_07d2;
						case 1:
							awaiter12 = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							_003C_003E1__state = -1;
							flag = true;
							goto IL_063b;
						default:
							goto IL_01ad;
						}
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						_003C_003E1__state = -1;
						flag = true;
						result = awaiter.GetResult();
						goto IL_0e68;
					}
					flag = (uint)num >> 31 != 0;
					if (!CS_0024_003C_003E8__locals28.isStopUnloadRunning)
					{
						flag = (uint)num >> 31 != 0;
						goto IL_049f;
					}
					flag = (uint)num >> 31 != 0;
					global::System.Func<bool> predicate = () => CS_0024_003C_003E8__locals28.isStopUnloadRunning;
					flag = (uint)num >> 31 != 0;
					flag = (uint)num >> 31 != 0;
					global::System.Threading.CancellationToken cancellationTokenOnDestroy = CS_0024_003C_003E8__locals28.GetCancellationTokenOnDestroy();
					flag = (uint)num >> 31 != 0;
					global::Cysharp.Threading.Tasks.UniTask uniTask = global::Cysharp.Threading.Tasks.UniTask.WaitWhile(predicate, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, cancellationTokenOnDestroy);
					flag = (uint)num >> 31 != 0;
					global::Cysharp.Threading.Tasks.UniTask<bool> task = uniTask.SuppressCancellationThrow();
					flag = (uint)num >> 31 != 0;
					global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter3;
					if (task.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter2 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
						flag = (uint)num >> 31 != 0;
						awaiter3 = awaiter2;
						goto IL_0471;
					}
					_003C_003E1__state = 0;
					_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter4 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter4, ref this);
					goto end_IL_0054;
					IL_09d3:
					DrawType drawType = CS_0024_003C_003E8__locals28.drawType;
					global::Sekai.UI.CustomRawImage viewTexture = CS_0024_003C_003E8__locals28.viewTexture;
					UIMovieTextureBase movieTexture = CS_0024_003C_003E8__locals28.movieTexture;
					if (drawType == DrawType.RenderTexture)
					{
						viewTexture.texture = movieTexture.Texture;
					}
					else
					{
						viewTexture.material = movieTexture.Material;
					}
					_003CplayTask_003E5__4 = CS_0024_003C_003E8__locals28.movieTexture.Play(0, CS_0024_003C_003E8__locals28.isLoop).AttachExternalCancellation(CS_0024_003C_003E8__locals28.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
					global::Cysharp.Threading.Tasks.UniTask task2 = CS_0024_003C_003E8__locals28.WaitFirstFrameAvailable();
					if (task2.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter5 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
						goto IL_0c17;
					}
					_003C_003E1__state = 4;
					_003C_003Eu__2 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter6 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task2);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter6, ref this);
					goto end_IL_0054;
					IL_0650:
					if (CS_0024_003C_003E8__locals28.IsAbandoned())
					{
						goto IL_0e88;
					}
					if (CS_0024_003C_003E8__locals28.movieTexture.CurrentStatus != UIMovieTextureBase.Status.Loading)
					{
						goto IL_07e7;
					}
					global::Cysharp.Threading.Tasks.UniTask task3 = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => CS_0024_003C_003E8__locals28.movieTexture == null || CS_0024_003C_003E8__locals28.movieTexture.CurrentStatus != UIMovieTextureBase.Status.Loading);
					if (task3.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter7 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
						goto IL_07d2;
					}
					_003C_003E1__state = 2;
					_003C_003Eu__2 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter8 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task3);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter8, ref this);
					goto end_IL_0054;
					IL_0953:
					global::Sekai.Movie.MovieLoadResult result2 = awaiter9.GetResult();
					bool flag2 = CS_0024_003C_003E8__locals28.IsAbandoned();
					if (result2 != global::Sekai.Movie.MovieLoadResult.Success)
					{
						ex = null;
						num2 = 13;
						goto IL_0ea2;
					}
					if (flag2)
					{
						goto IL_0e2b;
					}
					goto IL_09d3;
					IL_0c17:
					awaiter5.GetResult();
					if (!CS_0024_003C_003E8__locals28.IsAbandoned())
					{
						CS_0024_003C_003E8__locals28.SetViewTextureVisible(isVisible: true);
						CS_0024_003C_003E8__locals28.PlayFrontCoverFadeOut();
						_003CisFadeDone_003E5__2 = true;
					}
					global::Cysharp.Threading.Tasks.UniTask<bool> task4 = _003CplayTask_003E5__4;
					if (task4.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task4);
						result = awaiter.GetResult();
						goto IL_0e68;
					}
					_003C_003E1__state = 5;
					_003C_003Eu__1 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task4);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter awaiter10 = new global::Cysharp.Threading.Tasks.UniTask<bool>.Awaiter(in task4);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter10, ref this);
					goto end_IL_0054;
					IL_07e7:
					if (CS_0024_003C_003E8__locals28.IsAbandoned())
					{
						goto IL_0e88;
					}
					UIMovieTextureBase movieTexture2 = CS_0024_003C_003E8__locals28.movieTexture;
					if (movieTexture2.CurrentStatus == UIMovieTextureBase.Status.Ready && movieTexture2.IsMoviePreloaded())
					{
						goto IL_09d3;
					}
					global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult> task5 = CS_0024_003C_003E8__locals28.LoadWithRetry();
					if (task5.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter9 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult>.Awaiter(in task5);
						goto IL_0953;
					}
					_003C_003E1__state = 3;
					_003C_003Eu__3 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult>.Awaiter(in task5);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult>.Awaiter awaiter11 = new global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult>.Awaiter(in task5);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter11, ref this);
					goto end_IL_0054;
					IL_063b:
					awaiter12.GetResult();
					goto IL_0650;
					IL_01ad:
					awaiter3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					_003C_003E1__state = -1;
					flag = true;
					IL_0471:
					if (awaiter3.GetResult())
					{
						goto IL_0e88;
					}
					IL_049f:
					if (CS_0024_003C_003E8__locals28.IsAbandoned())
					{
						goto IL_0e88;
					}
					CS_0024_003C_003E8__locals28.SetViewTextureVisible(isVisible: false);
					if (CS_0024_003C_003E8__locals28.movieTexture.CurrentStatus != UIMovieTextureBase.Status.Stopping)
					{
						goto IL_0650;
					}
					global::Cysharp.Threading.Tasks.UniTask task6 = global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => CS_0024_003C_003E8__locals28.movieTexture == null || CS_0024_003C_003E8__locals28.movieTexture.CurrentStatus != UIMovieTextureBase.Status.Stopping);
					if (task6.Status != global::Cysharp.Threading.Tasks.UniTaskStatus.Pending)
					{
						awaiter12 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task6);
						goto IL_063b;
					}
					_003C_003E1__state = 1;
					_003C_003Eu__2 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task6);
					flag = false;
					global::Cysharp.Threading.Tasks.UniTask.Awaiter awaiter13 = new global::Cysharp.Threading.Tasks.UniTask.Awaiter(in task6);
					flag = false;
					_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter13, ref this);
					goto end_IL_0054;
					IL_07d2:
					awaiter7.GetResult();
					goto IL_07e7;
					end_IL_0054:;
				}
				catch (global::System.Exception ex2)
				{
					try
					{
						if (ex2 is object)
						{
							_003ChasPendingException_003E5__3 = true;
							throw;
						}
						throw ex2;
					}
					catch (global::System.Exception ex3)
					{
						ex = ex3;
						num2 = 0;
					}
					goto IL_0ea2;
				}
				flag = false;
				ex = null;
				num2 = 12;
				IL_0ea2:
				try
				{
					if (flag && !_003CisFadeDone_003E5__2 && !CS_0024_003C_003E8__locals28.IsAbandoned())
					{
						try
						{
							CS_0024_003C_003E8__locals28.PlayFrontCoverFadeOut();
						}
						catch (global::System.Exception)
						{
							if (!_003ChasPendingException_003E5__3)
							{
								throw;
							}
						}
					}
					if (ex != null)
					{
						throw ex;
					}
				}
				catch (global::System.Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				if ((uint)num2 <= 35u && (((1L << num2) & 1L) | (long)((((ulong)(1L << num2) >> 13) & 1L) << 13) | (long)((((ulong)(1L << num2) >> 35) & 1L) << 35)) != 0L)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetResult();
				}
				return;
				IL_0e88:
				ex = null;
				num2 = 13;
				goto IL_0ea2;
				IL_0e2b:
				ex = null;
				num2 = 13;
				goto IL_0ea2;
				IL_0e68:
				_003CplayTask_003E5__4 = default;
				ex = null;
				num2 = 35;
				goto IL_0ea2;
			}

			[global::System.Diagnostics.DebuggerHiddenAttribute]
			public void SetStateMachine(global::System.Runtime.CompilerServices.IAsyncStateMachine stateMachine)
			{
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}
		}

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("動画AssetBundle名")]
		private string movieAssetBundleName;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("描画タイプ")]
		private DrawType drawType;

		[global::UnityEngine.HeaderAttribute("ループするか")]
		[global::UnityEngine.SerializeField]
		private bool isLoop;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("何秒前に終了とするか")]
		private float finishOffset;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("true:黒, false:白")]
		private bool isBlackFade = true;

		[global::UnityEngine.SerializeField]
		[global::UnityEngine.HeaderAttribute("Fade時間")]
		private float duration = 0.1f;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage viewTexture;

		private UIMovieTextureBase movieTexture;

		private bool isReleased;

		private float lastAutoStopRequestTime = float.NegativeInfinity;

		private const float AutoStopRetryInterval = 1f;

		private bool isStopUnloadRunning;

		private const float LoadingWaitTimeoutSeconds = 10f;

		private const int LoadRetryCount = 5;

		private const float LoadRetryIntervalSeconds = 0.3f;

		private const float LoadAttemptTimeoutSeconds = 10f;

		private const float FirstFrameWaitTimeoutSeconds = 1f;

		private const float DeferredReleaseTimeoutSeconds = 30f;

		private global::UnityEngine.GameObject selfDestructTarget;

		private bool isReleasePending;

		private ColorFader frontCoverFader;

		public string MovieAssetBundleName => movieAssetBundleName;

		public void Initialize(ColorFader frontCoverFader)
		{
			UIMovieTextureBase uIMovieTextureBase = movieTexture;
			isReleased = false;
			lastAutoStopRequestTime = float.NegativeInfinity;
			if (uIMovieTextureBase == null)
			{
				movieTexture = global::CP.GameObjectUtility.Instantiate<UIMovieTextureBase>(global::UnityEngine.Resources.Load<global::UnityEngine.GameObject>((drawType != DrawType.RenderTexture) ? "UI/UIParts/UIPartsMovieTexture" : "UI/UIParts/UIPartsMovieRenderTexture"), transform);
			}
			movieTexture.Initialize();
			if (drawType == DrawType.Normal)
			{
				(movieTexture as UIMovieTexture).TargetGraphic.enabled = false;
			}
			if ((uint)(movieTexture.CurrentStatus + -3) <= 1u)
			{
				StopAndUnload().Forget((global::System.Exception e) =>
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, string.Format("特殊背景動画の停止・アンロードに失敗(Initialize): ab={0}, isLoop={1}, {2}", movieAssetBundleName, isLoop, e));
				});
			}
			this.frontCoverFader = frontCoverFader;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult> Load()
		{
			UIMovieTextureBase uIMovieTextureBase = movieTexture;
			return (uIMovieTextureBase == null || isReleased) ? global::Sekai.Movie.MovieLoadResult.Aborted : (await uIMovieTextureBase.Load(movieAssetBundleName));
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CLoadWithRetry_003Ed__26))]
		private global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Movie.MovieLoadResult> LoadWithRetry()
		{
			_003CLoadWithRetry_003Ed__26 obj = new _003CLoadWithRetry_003Ed__26
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder<global::Sekai.Movie.MovieLoadResult>)obj._003C_003Et__builder).Task;
		}

		private bool IsAbandoned()
		{
			if (!isReleased)
			{
				if (isReleasePending)
				{
					return true;
				}
				if (this == null)
				{
					return true;
				}
				return movieTexture == null;
			}
			return true;
		}

		private void PlayFrontCoverFadeOut()
		{
			if (!(frontCoverFader == null))
			{
				bool flag = isBlackFade;
				ColorFader colorFader = frontCoverFader;
				float num = duration;
				global::UnityEngine.Color wHITE_ALPHA_ = ColorUtility.WHITE_ALPHA_0;
				global::UnityEngine.Color bLACK_ALPHA_ = ColorUtility.BLACK_ALPHA_0;
				colorFader.Play(flag ? bLACK_ALPHA_ : wHITE_ALPHA_, 0f, num);
			}
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CPlay_003Ed__29))]
		public global::Cysharp.Threading.Tasks.UniTask Play()
		{
			_003CPlay_003Ed__29 obj = new _003CPlay_003Ed__29
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private void SetViewTextureVisible(bool isVisible)
		{
			if (!(viewTexture == null))
			{
				viewTexture.enabled = isVisible;
			}
		}

		public void HideVisual()
		{
			SetViewTextureVisible(isVisible: false);
		}

		private async global::Cysharp.Threading.Tasks.UniTask WaitFirstFrameAvailable()
		{
			_003C_003Ec__DisplayClass32_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass32_0();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			CS_0024_003C_003E8__locals8.deadline = global::UnityEngine.Time.realtimeSinceStartup + 1f;
			CS_0024_003C_003E8__locals8.isTimeout = false;
			await global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() =>
			{
				if (!CS_0024_003C_003E8__locals8._003C_003E4__this.IsAbandoned())
				{
					if (CS_0024_003C_003E8__locals8._003C_003E4__this.movieTexture.FrameInfo != null)
					{
						return true;
					}
					if (!(global::UnityEngine.Time.realtimeSinceStartup >= CS_0024_003C_003E8__locals8.deadline))
					{
						return false;
					}
					CS_0024_003C_003E8__locals8.isTimeout = true;
					return true;
				}
				return true;
			});
			if (CS_0024_003C_003E8__locals8 == null)
			{
				throw new global::System.NullReferenceException();
			}
		}

		private bool IsAutoStopTiming()
		{
			if (movieTexture.FrameInfo == null)
			{
				return false;
			}
			if (!(movieTexture.TotalTime <= 0f))
			{
				if (isLoop)
				{
					return false;
				}
				if (movieTexture.CurrentTime < movieTexture.TotalTime - finishOffset)
				{
					return false;
				}
				return global::UnityEngine.Time.unscaledTime - lastAutoStopRequestTime >= 1f;
			}
			return false;
		}

		private void Update()
		{
			if (!(movieTexture == null) && movieTexture.CurrentStatus == UIMovieTextureBase.Status.Play && IsAutoStopTiming())
			{
				lastAutoStopRequestTime = global::UnityEngine.Time.unscaledTime;
				Release().Forget();
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask<bool> Release()
		{
			bool result;
			if (movieTexture == null)
			{
				result = true;
				return result;
			}
			if (isReleased)
			{
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => isStopUnloadRunning, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
				result = movieTexture == null;
			}
			else
			{
				if (isReleasePending)
				{
					result = false;
					return result;
				}
				UIMovieTextureBase.Status currentStatus = movieTexture.CurrentStatus;
				if (currentStatus != UIMovieTextureBase.Status.Loading)
				{
					isReleased = true;
					try
					{
						if (await StopAndUnload())
						{
							movieTexture = null;
							result = true;
							return result;
						}
					}
					catch (global::System.Exception ex)
					{
						isReleased = false;
						global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"特殊背景動画の停止・解放に失敗: ab={movieAssetBundleName}, isLoop={isLoop}, status={movieTexture?.CurrentStatus}, {ex}");
						result = false;
						return result;
					}
					isReleased = false;
					result = false;
				}
				else
				{
					isReleasePending = (currentStatus & (UIMovieTextureBase.Status)0xFF) != 0;
					result = false;
				}
			}
			return result;
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> StopAndUnload()
		{
			UIMovieTextureBase mt = movieTexture;
			bool result;
			if (!(mt == null))
			{
				if (!isStopUnloadRunning)
				{
					isStopUnloadRunning = true;
					SetViewTextureVisible(isVisible: false);
					try
					{
						if (mt.CurrentStatus == UIMovieTextureBase.Status.Loading)
						{
							float deadline = global::UnityEngine.Time.realtimeSinceStartup + 10f;
							await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => mt != null && mt.CurrentStatus == UIMovieTextureBase.Status.Loading && global::UnityEngine.Time.realtimeSinceStartup < deadline);
							if (!(mt != null) || mt.CurrentStatus != UIMovieTextureBase.Status.Loading)
							{
								goto IL_04f8;
							}
							result = false;
							goto end_IL_0284;
						}
						IL_04f8:
						await mt.Stop();
						await mt.Unload();
						result = true;
						end_IL_0284:;
					}
					finally
					{
						isStopUnloadRunning = false;
					}
					return result;
				}
				await global::Cysharp.Threading.Tasks.UniTask.WaitWhile(() => isStopUnloadRunning, global::Cysharp.Threading.Tasks.PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy()).SuppressCancellationThrow();
			}
			result = true;
			return result;
		}

		public void RequestSelfDestruct(global::UnityEngine.GameObject rootObject)
		{
			if (!(selfDestructTarget != null))
			{
				selfDestructTarget = rootObject;
				DeferredReleaseAndDestroyAsync().Forget((global::System.Exception e) =>
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"特殊背景動画の遅延解放に失敗: ab={movieAssetBundleName}, {e}");
				});
			}
		}

		[global::System.Runtime.CompilerServices.AsyncStateMachineAttribute(typeof(_003CDeferredReleaseAndDestroyAsync_003Ed__38))]
		private global::Cysharp.Threading.Tasks.UniTask DeferredReleaseAndDestroyAsync()
		{
			_003CDeferredReleaseAndDestroyAsync_003Ed__38 obj = new _003CDeferredReleaseAndDestroyAsync_003Ed__38
			{
				_003C_003E1__state = -1,
				_003C_003E4__this = this
			};
			obj.MoveNext();
			return ((global::Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskMethodBuilder)obj._003C_003Et__builder).Task;
		}

		private void OnDestroy()
		{
			ReleaseWithFallbackAsync().Forget((global::System.Exception e) =>
			{
			});
		}

		private async global::Cysharp.Threading.Tasks.UniTask ReleaseWithFallbackAsync()
		{
			await Release();
			await global::Cysharp.Threading.Tasks.UniTask.Yield();
			if (!isStopUnloadRunning && global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.IsMoviePreloaded(movieAssetBundleName))
			{
				await global::CP.SingletonMonoBehaviour<global::Sekai.Movie.MovieManager>.Instance.ForceFree(movieAssetBundleName);
			}
		}
	}
}
