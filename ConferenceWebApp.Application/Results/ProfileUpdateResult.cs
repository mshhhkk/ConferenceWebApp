using ConferenceWebApp.Application.DTOs.PersonalAccountDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConferenceWebApp.Application.Results;

public sealed record ProfileUpdateResult(UserProfileDTO UserProfile, int ReportsAdded);
