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
    public partial class User
    {
        public Guid Id { get; set; }

        public string Firstname { get; set; } = null!;

        public string Lastname { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string Photo { get; set; }

        public string Club { get; set; } = null!;

        public string Microsite { get; set; } = null!;

        public string Role { get; set; } = null!;

        public virtual ICollection<AnswerVote> AnswerVotes { get; set; } = new List<AnswerVote>();

        public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();

        public virtual NotificationPreference NotificationPreference { get; set; }

        public virtual ICollection<Question> Questions { get; set; } = new List<Question>();
    }
}
