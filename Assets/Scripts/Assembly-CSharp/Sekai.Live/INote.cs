using System.Collections.Generic;

namespace Sekai.Live
{
	public interface INote
	{
		

		float OffsetJudgeTime { get; }

		int DefaultLeftLane { get; }

		int DefaultRightLane { get; }

		int LaneStart { get; set; }

		int LaneEnd { get; set; }

		float LaneStartF { get; set; }

		float LaneEndF { get; set; }

		float JudgeLaneStart { get; set; }

		float JudgeLaneEnd { get; set; }

		float Progress { get; }

		

		

		

		NoteCategory Category { get; }

		NoteType Type { get; }

		

		

		INote ParentNote { get; }

		INote ChildNote { get; }

		INote PairNote { get; }

		global::System.Collections.Generic.List<global::Sekai.Live.INote> ViewNoteList { get; set; }

		bool IsSkip { get; }

		int Id { get; }
	}
}
