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
    public partial class NotificationPreference
    {
        public Guid UserId { get; set; }

        public bool NotifyOnNewClubQuestion { get; set; }

        public bool NotifyOnAnswerPublishedOnMyQuestion { get; set; }

        public bool NotifyOnAnswerToMyQuestionMarkedOfficial { get; set; }

        public bool NotifyOnMyQuestionOrAnswerModifiedByAdmin { get; set; }

        public bool NotifyOnAnyOfficialAnswerInQuestionIrelated { get; set; }

        public bool NotifyOnQuestionIrelatedModifiedByAuthor { get; set; }

        public bool NotifyOnNewAnswerInQuestionIrelated { get; set; }

        public virtual User User { get; set; } = null!;
    }
}
