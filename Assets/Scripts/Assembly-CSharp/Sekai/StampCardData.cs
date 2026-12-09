using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.Extensions;
using UnityEngine;

namespace Sekai
{
	public class StampCardData
	{
		private enum AchievementType
		{
			AM = 1,
			PM
		}

		

		

		

		public int CardId { get; private set; }

		public int SheetId { get; private set; } = -1;

		public int GroupId { get; private set; } = -1;

		public int CampaignId { get; private set; } = -1;

		public bool IsDummy
		{
			get
			{
				
				
				return false;
			}
		}

		

		public void Setup(int campaignId, int cardId)
		{
			CampaignId = campaignId;
			CardId = cardId;
			
		}

		

		

		private void CreateMissionData()
		{
			
			
			
			
			
			
			
			
			
		}

		

		private void CreateMasterData()
		{
			
			
			
			
			
			
			
			
		}
	}
}
