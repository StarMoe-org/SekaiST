using System;
using CP;
using Sekai.Extensions;

namespace Sekai
{
	public class BlockUserViewData
	{
		public string Name { get; }

		public string Comment { get; }

		public CardThumbnailViewDataBase LeaderCardInfo { get; }

		public UserProfileHonor[] HonorInfoes { get; }

		

		public long UserId { get; }

		public PlayerFrameModel PlayerFrameModel { get; }

		public BlockUserViewData(UserBlockData data)
		{
			UserId = data.opponentUserId;
			
			
			
			
			
			
			
		}
	}
}
