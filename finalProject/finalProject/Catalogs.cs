using System;
using System.Collections.Generic;
using System.Linq;

namespace finalProject
{
    class Catalogs
    {
        public static class ExpertiseCatalog
        {
            //מילון המסלולים בכל התמחות
            public static Dictionary<ExpertiseType, List<TrackType>> ExpertiseToTracks = new Dictionary<ExpertiseType, List<TrackType>>
            {
                { ExpertiseType.ComputerScience, new List<TrackType> { TrackType.SoftwareEngineering, TrackType.Cybersecurity } },
                { ExpertiseType.Psychology, new List<TrackType> { TrackType.ClinicalPsychology, TrackType.OrganizationalPsychology } },
                { ExpertiseType.Biology, new List<TrackType> { TrackType.Bioinformatics, TrackType.BiologyResearch } },
                { ExpertiseType.Education, new List<TrackType> { TrackType.EducationTech, TrackType.SpecialEducation } },
                { ExpertiseType.Business, new List<TrackType> { TrackType.BusinessManagement, TrackType.Accounting } },
                { ExpertiseType.Law, new List<TrackType> { TrackType.CriminalLaw, TrackType.InternationalLaw } },
                { ExpertiseType.Medicine, new List<TrackType> { TrackType.InternalMedicine, TrackType.Surgery } },
            };
        }

        public static class TrackCatalog
        {
            public static Dictionary<TrackType, List<Course>> DefaultCourses = new Dictionary<TrackType, List<Course>>
            {
                { TrackType.SoftwareEngineering, new List<Course>
                    {
                        new Course { Name = "OOP", Credits = 4, TrackType = TrackType.SoftwareEngineering },
                        new Course { Name = "Data Structures", Credits = 4, TrackType = TrackType.SoftwareEngineering },
                        new Course { Name = "Algorithms", Credits = 4, TrackType = TrackType.SoftwareEngineering },
                        new Course { Name = "Software Design", Credits = 3, TrackType = TrackType.SoftwareEngineering },
                        new Course { Name = "Databases", Credits = 3, TrackType = TrackType.SoftwareEngineering }
                    }
                },
                { TrackType.Cybersecurity, new List<Course>
                    {
                        new Course { Name = "Network Security", Credits = 4, TrackType = TrackType.Cybersecurity },
                        new Course { Name = "Ethical Hacking", Credits = 4, TrackType = TrackType.Cybersecurity },
                        new Course { Name = "Encryption", Credits = 3, TrackType = TrackType.Cybersecurity },
                        new Course { Name = "Cyber Defense", Credits = 3, TrackType = TrackType.Cybersecurity },
                        new Course { Name = "Malware Analysis", Credits = 3, TrackType = TrackType.Cybersecurity }
                    }
                },
                { TrackType.ClinicalPsychology, new List<Course>
                    {
                        new Course { Name = "Diagnosis", Credits = 3, TrackType = TrackType.ClinicalPsychology },
                        new Course { Name = "Therapy Techniques", Credits = 3, TrackType = TrackType.ClinicalPsychology },
                        new Course { Name = "Abnormal Psychology", Credits = 3, TrackType = TrackType.ClinicalPsychology },
                        new Course { Name = "Clinical Internship", Credits = 4, TrackType = TrackType.ClinicalPsychology }
                    }
                },
                { TrackType.OrganizationalPsychology, new List<Course>
                     {
                        new Course { Name = "HR Practices", Credits = 3, TrackType = TrackType.OrganizationalPsychology },
                        new Course { Name = "Organizational Behavior", Credits = 3, TrackType = TrackType.OrganizationalPsychology },
                        new Course { Name = "Workplace Motivation", Credits = 3, TrackType = TrackType.OrganizationalPsychology }
                    }
                },
                { TrackType.Bioinformatics, new List<Course>
                    {
                        new Course { Name = "Genomics", Credits = 3, TrackType = TrackType.Bioinformatics },
                        new Course { Name = "Data Analysis", Credits = 3, TrackType = TrackType.Bioinformatics },
                        new Course { Name = "Python for Biology", Credits = 3, TrackType = TrackType.Bioinformatics },
                        new Course { Name = "Computational Biology", Credits = 4, TrackType = TrackType.Bioinformatics }
                    }
                },
                { TrackType.BiologyResearch, new List<Course>
                    {
                        new Course { Name = "Cell Biology", Credits = 3, TrackType = TrackType.BiologyResearch },
                        new Course { Name = "Lab Techniques", Credits = 3, TrackType = TrackType.BiologyResearch },
                        new Course { Name = "Microbiology", Credits = 3, TrackType = TrackType.BiologyResearch },
                        new Course { Name = "Molecular Biology", Credits = 4, TrackType = TrackType.BiologyResearch }
                    }
                },
                { TrackType.EducationTech, new List<Course>
                    {
                        new Course { Name = "Educational Software", Credits = 3, TrackType = TrackType.EducationTech },
                        new Course { Name = "Pedagogy", Credits = 3, TrackType = TrackType.EducationTech },
                        new Course { Name = "EdTech Tools", Credits = 3, TrackType = TrackType.EducationTech },
                        new Course { Name = "Digital Classrooms", Credits = 3, TrackType = TrackType.EducationTech }
                    }
                },
                { TrackType.SpecialEducation, new List<Course>
                    {
                        new Course { Name = "Inclusive Teaching", Credits = 3, TrackType = TrackType.SpecialEducation },
                        new Course { Name = "Learning Disabilities", Credits = 3, TrackType = TrackType.SpecialEducation },
                        new Course { Name = "Behavioral Strategies", Credits = 3, TrackType = TrackType.SpecialEducation }
                    }
                },
                { TrackType.BusinessManagement, new List<Course>
                    {
                        new Course { Name = "Finance", Credits = 3, TrackType = TrackType.BusinessManagement },
                        new Course { Name = "Marketing", Credits = 3, TrackType = TrackType.BusinessManagement },
                        new Course { Name = "Strategy", Credits = 3, TrackType = TrackType.BusinessManagement },
                        new Course { Name = "Economics", Credits = 3, TrackType = TrackType.BusinessManagement },
                        new Course { Name = "Project Management", Credits = 3, TrackType = TrackType.BusinessManagement }
                    }
                },
                { TrackType.Accounting, new List<Course>
                    {
                        new Course { Name = "Financial Accounting", Credits = 3, TrackType = TrackType.Accounting },
                        new Course { Name = "Auditing", Credits = 3, TrackType = TrackType.Accounting },
                        new Course { Name = "Tax Law", Credits = 3, TrackType = TrackType.Accounting },
                        new Course { Name = "ERP Systems", Credits = 3, TrackType = TrackType.Accounting }
                    }
                },
                { TrackType.CriminalLaw, new List<Course>
                    {
                        new Course { Name = "Criminal Procedure", Credits = 3, TrackType = TrackType.CriminalLaw },
                        new Course { Name = "Evidence", Credits = 3, TrackType = TrackType.CriminalLaw },
                        new Course { Name = "Criminology", Credits = 3, TrackType = TrackType.CriminalLaw },
                        new Course { Name = "Case Law", Credits = 3, TrackType = TrackType.CriminalLaw }
                    }
                },
                { TrackType.InternationalLaw, new List<Course>
                    {
                        new Course { Name = "International Relations", Credits = 3, TrackType = TrackType.InternationalLaw },
                        new Course { Name = "UN Law", Credits = 3, TrackType = TrackType.InternationalLaw },
                        new Course { Name = "Human Rights", Credits = 3, TrackType = TrackType.InternationalLaw },
                        new Course { Name = "Conflict Resolution", Credits = 3, TrackType = TrackType.InternationalLaw }
                    }
                },
                { TrackType.InternalMedicine, new List<Course>
                    {
                        new Course { Name = "Physiology", Credits = 3, TrackType = TrackType.InternalMedicine },
                        new Course { Name = "Diagnostics", Credits = 3, TrackType = TrackType.InternalMedicine },
                        new Course { Name = "Pharmacology", Credits = 3, TrackType = TrackType.InternalMedicine },
                         new Course { Name = "Internal Organs", Credits = 3, TrackType = TrackType.InternalMedicine }
                    }
                },
                { TrackType.Surgery, new List<Course>
                    {
                        new Course { Name = "Anatomy", Credits = 3, TrackType = TrackType.Surgery },
                        new Course { Name = "Surgical Tools", Credits = 3, TrackType = TrackType.Surgery },
                        new Course { Name = "Operating Room Safety", Credits = 3, TrackType = TrackType.Surgery },
                        new Course { Name = "Post-Op Care", Credits = 3, TrackType = TrackType.Surgery }
                    }
                }
            };
        }

    }
}
