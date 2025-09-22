namespace ConsoleApp7.assi5
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
        // Q1
        enum WeekDays { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }

        // Q2
        enum Season { Spring, Summer, Autumn, Winter }

        // Q3 & Q6
        [Flags]
        enum Permissions
        {
            None = 0,
            Read = 1,
            Write = 2,
            Delete = 4,
            Execute = 8
        }

        // Q4
        enum Colors { Red, Green, Blue, Yellow, Black, White }

        // Q5
        class PermissionItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public PermissionItem(int id, string name) { Id = id; Name = name; }
            public override string ToString() => $"{Name}({Id})";
        }

        // Q5
        class Role
        {
            public string Name { get; set; }
            public List<PermissionItem> Permissions { get; set; } = new List<PermissionItem>();
            public Role(string name) { Name = name; }
            public override string ToString() => Name;
        }

        // Q5
        class User
        {
            public string Name { get; set; }
            public List<Role> Roles { get; set; } = new List<Role>();
            public User(string name) { Name = name; }
        }

        class Program
        {
            static void Main()
            {
                // Q1
                Console.WriteLine("WeekDays:");
                foreach (var d in Enum.GetValues(typeof(WeekDays)))
                    Console.WriteLine(d);
                Console.WriteLine();

                // Q2
                Console.WriteLine("Seasons:");
                foreach (Season s in Enum.GetValues(typeof(Season)))
                    Console.WriteLine($"{s} -> {GetSeasonMonthRange(s)}");
                Console.WriteLine();

                // Q3 & Q6
                Console.WriteLine("Permissions:");
                Permissions variable = Permissions.Read;
                Console.WriteLine($"Start: {variable}");
                variable |= Permissions.Execute;
                Console.WriteLine(variable);
                variable |= Permissions.Write;
                Console.WriteLine(variable);
                bool hasExecute = (variable & Permissions.Execute) == Permissions.Execute;
                Console.WriteLine($"Has Execute? {hasExecute}");
                variable ^= Permissions.Execute;
                Console.WriteLine(variable);
                variable ^= Permissions.Execute;
                Console.WriteLine(variable);
                variable &= ~Permissions.Write;
                Console.WriteLine(variable);
                Console.WriteLine($"Has Write? {variable.HasFlag(Permissions.Write)}");
                if (variable.HasFlag(Permissions.Read) && variable.HasFlag(Permissions.Execute))
                    Console.WriteLine("Allowed");
                else
                    Console.WriteLine("Denied");
                if (variable.HasFlag(Permissions.Delete))
                    Console.WriteLine("Can delete");
                else
                    Console.WriteLine("Cannot delete");
                if (variable == Permissions.None)
                    Console.WriteLine("No access");
                Console.WriteLine();

                // Q5
                Console.WriteLine("User/Role/Permission:");
                var pRead = new PermissionItem(1, "Read");
                var pWrite = new PermissionItem(2, "Write");
                var pDelete = new PermissionItem(3, "Delete");
                var adminRole = new Role("Admin");
                adminRole.Permissions.AddRange(new[] { pRead, pWrite, pDelete });
                var devRole = new Role("Developer");
                devRole.Permissions.AddRange(new[] { pRead, pWrite });
                var user = new User("Asmaa");
                user.Roles.Add(devRole);
                user.Roles.Add(adminRole);
                PrintUserRolesAndPermissions(user);
                Console.WriteLine();

                // Q7
                Console.WriteLine("CanPerformAction:");
                var userPerms = Permissions.Read | Permissions.Execute;
                var req1 = new Permissions[] { Permissions.Read, Permissions.Execute };
                var req2 = new Permissions[] { Permissions.Delete };
                Console.WriteLine(CanPerformAction(userPerms, req1));
                Console.WriteLine(CanPerformAction(userPerms, req2));
                Console.WriteLine();

                // Q8
                Console.WriteLine("CalculateAverage:");
                int[] arr1 = null;
                Console.WriteLine(CalculateAverage(arr1));
                int[] arr2 = new int[] { };
                Console.WriteLine(CalculateAverage(arr2));
                int[] arr3 = new int[] { -5, -10, -3 };
                Console.WriteLine(CalculateAverage(arr3));
                int[] arr4 = new int[] { 5, 5, 10, 2000, 500 };
                Console.WriteLine(CalculateAverage(arr4));
            }

            // Q2
            static string GetSeasonMonthRange(Season s)
            {
                switch (s)
                {
                    case Season.Spring: return "March - May";
                    case Season.Summer: return "June - August";
                    case Season.Autumn: return "September - November";
                    case Season.Winter: return "December - February";
                    default: return "";
                }
            }

            // Q5
            static void PrintUserRolesAndPermissions(User u)
            {
                Console.WriteLine($"User: {u.Name}");
                foreach (var r in u.Roles)
                {
                    Console.WriteLine($" Role: {r.Name}");
                    foreach (var p in r.Permissions)
                        Console.WriteLine($"   - {p.Name} ({p.Id})");
                }
            }

            // Q7
            static bool CanPerformAction(Permissions userPermissions, Permissions[] requiredPermissions)
            {
                if (requiredPermissions == null || requiredPermissions.Length == 0) return false;
                if (userPermissions == Permissions.None) return false;
                foreach (var req in requiredPermissions)
                    if (!userPermissions.HasFlag(req)) return false;
                if (requiredPermissions.Contains(Permissions.Delete) && !userPermissions.HasFlag(Permissions.Execute))
                    return false;
                if (requiredPermissions.Contains(Permissions.Write) && !userPermissions.HasFlag(Permissions.Read))
                    return false;
                return true;
            }

            // Q8
            static int CalculateAverage(int[] numbers)
            {
                if (numbers == null || numbers.Length == 0) return -1;
                var valid = new List<int>();
                foreach (var x in numbers)
                {
                    if (x < 0) continue;
                    if (x > 1000) continue;
                    valid.Add(x);
                }
                if (valid.Count == 0) return -1;
                var unique = valid.Distinct().ToArray();
                int sum = unique.Sum();
                int count = unique.Length;
                double avg = (double)sum / count;
                return (int)Math.Round(avg);
            }
        }
    


}
