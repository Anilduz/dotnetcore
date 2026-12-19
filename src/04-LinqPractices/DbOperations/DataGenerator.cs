using System;
using System.Linq;
using LinqPractices.Entities;

namespace LinqPractices.DbOperations
{
    public class DataGenerator
    {
         public static void Initialize()
        {
            using(var context = new LinqDbContext() )
            {
                if (context.Students.Any())
                {
                    return;
                }
                else
                {
                    context.Students.AddRange(
                        new Student()
                        {
                            Name = "Deniz",
                            Surname = "Yıldız",
                            ClassId = 1
                        },

                        new Student()
                         {
                             Name = "Kerem",
                             Surname = "Yıldız",
                             ClassId = 2
                         },


                        new Student()
                          {
                              Name = "Ece",
                              Surname = "Yıldız",
                              ClassId = 5
                          },
                         new Student()
                         {
                             Name = "Mert",
                             Surname = "Aksoy",
                             ClassId = 5
                         },
                          new Student()
                          {
                              Name = "Zeynep",
                              Surname = "Arslan",
                              ClassId = 5
                          },
                           new Student()
                           {
                               Name = "Elif",
                               Surname = "Arslan",
                               ClassId = 5
                           },
                            new Student()
                            {
                                Name = "Cem",
                                Surname = "Kaya",
                                ClassId = 5
                            },

                         new Student()
                          {
                              Name = "Burak",
                              Surname = "Yıldız",
                              ClassId = 3
                          }

                    );
                    context.SaveChanges();
                }
            }
        }
    }
}
