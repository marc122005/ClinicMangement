using ClinicMangementSystem.Contexts;
using ClinicMangementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ClinicMangementSystem.DataSeeding
{
    // Seeds clinics, doctors and patients from DataSeeding/Files/*.json.
    //   clinics  -> only when the Clinics table is empty
    //   doctors  -> skipped if a doctor with the same Email or Phone exists.
    //               "clinicId" in doctors.json = the clinic's position (1-based) in clinics.json,
    //               resolved to the real database id by clinic name (ids in the DB may not start at 1)
    //   patients -> skipped if a patient with the same Phone (or Email) exists
    public static class ClinicDataSeeder
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() } // "Consultant", "Male", ...
        };

        public static async Task SeedAsync(ClinicDBContext context, string folderPath, ILogger logger, CancellationToken cancellationToken)
        {
            try
            {
                // Clinics first: doctors depend on them
                await SeedClinicsAsync(context, folderPath, logger, cancellationToken);
                await SeedDoctorsAsync(context, folderPath, logger, cancellationToken);
                await SeedPatientsAsync(context, folderPath, logger, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding data.");
                throw;
            }
        }

        private static async Task SeedClinicsAsync(ClinicDBContext context, string folderPath, ILogger logger, CancellationToken ct)
        {
            if (await context.Clinics.AnyAsync(ct))
            {
                logger.LogInformation("Clinics: table already has data, skipping.");
                return;
            }

            var clinics = LoadFromJson<Clinic>(folderPath, "clinics.json");
            context.Clinics.AddRange(clinics);
            await context.SaveChangesAsync(ct);
            logger.LogInformation("Clinics: seeded {Count} clinic(s).", clinics.Count);
        }

        private static async Task SeedDoctorsAsync(ClinicDBContext context, string folderPath, ILogger logger, CancellationToken ct)
        {
            var doctors = LoadFromJson<Doctor>(folderPath, "doctors.json");

            var existing = await context.Doctors
                .Select(d => new { d.Email, d.Phone })
                .ToListAsync(ct);
            var existingEmails = existing.Select(d => d.Email).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var existingPhones = existing.Select(d => d.Phone).ToHashSet();
            // Map "position in clinics.json" -> real clinic id in the database (by name)
            var seedClinicNames = LoadFromJson<Clinic>(folderPath, "clinics.json").Select(c => c.Name).ToList();
            var clinicIdsByName = (await context.Clinics.Select(c => new { c.Name, c.Id }).ToListAsync(ct))
                .ToDictionary(c => c.Name, c => c.Id, StringComparer.OrdinalIgnoreCase);

            var newDoctors = new List<Doctor>();
            foreach (var doctor in doctors)
            {
                if (existingEmails.Contains(doctor.Email) || existingPhones.Contains(doctor.Phone))
                    continue;

                var index = doctor.ClinicId - 1;
                if (index < 0 || index >= seedClinicNames.Count
                    || !clinicIdsByName.TryGetValue(seedClinicNames[index], out var realClinicId))
                {
                    logger.LogWarning("Doctors: skipped {Name}, its clinic (#{ClinicId} in clinics.json) was not found in the database.",
                        doctor.FullName, doctor.ClinicId);
                    continue;
                }
                doctor.ClinicId = realClinicId;

                newDoctors.Add(doctor);
                existingEmails.Add(doctor.Email);
                existingPhones.Add(doctor.Phone);
            }

            if (newDoctors.Count == 0)
            {
                logger.LogInformation("Doctors: nothing to seed.");
                return;
            }

            context.Doctors.AddRange(newDoctors);
            await context.SaveChangesAsync(ct);
            logger.LogInformation("Doctors: seeded {Count} new doctor(s).", newDoctors.Count);
        }

        private static async Task SeedPatientsAsync(ClinicDBContext context, string folderPath, ILogger logger, CancellationToken ct)
        {
            var patients = LoadFromJson<Patient>(folderPath, "patients.json");

            var existing = await context.Patients
                .Select(p => new { p.Phone, p.Email })
                .ToListAsync(ct);
            var existingPhones = existing.Select(p => p.Phone).ToHashSet();
            var existingEmails = existing.Where(p => p.Email != null).Select(p => p.Email!).ToHashSet(StringComparer.OrdinalIgnoreCase);

            var newPatients = new List<Patient>();
            foreach (var patient in patients)
            {
                if (existingPhones.Contains(patient.Phone)
                    || (patient.Email != null && existingEmails.Contains(patient.Email)))
                    continue;

                newPatients.Add(patient);
                existingPhones.Add(patient.Phone);
                if (patient.Email != null) existingEmails.Add(patient.Email);
            }

            if (newPatients.Count == 0)
            {
                logger.LogInformation("Patients: nothing to seed.");
                return;
            }

            context.Patients.AddRange(newPatients);
            await context.SaveChangesAsync(ct);
            logger.LogInformation("Patients: seeded {Count} new patient(s).", newPatients.Count);
        }

        private static List<T> LoadFromJson<T>(string folderPath, string fileName)
        {
            var filePath = Path.Combine(folderPath, fileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Seed file not found: {filePath}", filePath);

            var jsonData = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<T>>(jsonData, JsonOptions) ?? [];
        }
    }
}
