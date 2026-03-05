// Copyright (C) 2025 Webbist
//
// This program is free software; you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation; either version 2 of the License, or
// (at your option) any later version.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program; if not, see <https://www.gnu.org/licenses/old-licenses/gpl-2.0.html>.

namespace Webbist.AideEnLigne.Data
{
    /// <summary>
    /// 
    /// </summary>
    public partial class Answer
    {
        public Guid Id { get; set; }

        public Guid QuestionId { get; set; }

        public Guid UserId { get; set; }

        public string Content { get; set; } = null!;

        public string Status { get; set; } = null!;

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string AttachmentName { get; set; }

        public Guid? ModifiedBy { get; set; }

        public virtual ICollection<AnswerVote> AnswerVotes { get; set; } = new List<AnswerVote>();

        public virtual Question Question { get; set; } = null!;

        public virtual User User { get; set; } = null!;
    }
}
