using System;
using System.Data;
using System.Linq;

public class Example
{
    public static void Main()
    {
        DataTable EmployeesDataTable = new DataTable();
        EmployeesDataTable.Columns.Add("ID", typeof(int));
        EmployeesDataTable.Columns.Add("Name", typeof(string));
        EmployeesDataTable.Columns.Add("Country", typeof(string));
        EmployeesDataTable.Columns.Add("Salary", typeof(Double));
        EmployeesDataTable.Columns.Add("Date", typeof(DateTime));
        EmployeesDataTable.Columns.Add("IsActive", typeof(bool));

        //Adding Primary Key
        EmployeesDataTable.PrimaryKey = new DataColumn[] { EmployeesDataTable.Columns["ID"] };

       

        //Add rows 
        EmployeesDataTable.Rows.Add(1, "Mohammed Abu-Hadhoud", "Jordan",5000, DateTime.Now,1);
        EmployeesDataTable.Rows.Add(2, "Ali Maher", "KSA",525.5, DateTime.Now,0);
        EmployeesDataTable.Rows.Add(3, "Lina Kamal", "Jordan",730.5, DateTime.Now,1);
        EmployeesDataTable.Rows.Add(4, "Fadi JAmeel", "Egypt",800, DateTime.Now,0);
        EmployeesDataTable.Rows.Add(5, "Omar Mahmoud", "Lebanon",7000, DateTime.Now, 0);
        EmployeesDataTable.Rows.Add(6, "Hanan Al-Mansour", "Kuwait", 6000, DateTime.Now, 1);
        EmployeesDataTable.Rows.Add(7, "Hanan Al-Mansour", "Kuwait", 6000, DateTime.Now, 1);


    //    Console.WriteLine("\nEmployees List:\n");
    
    //    foreach (DataRow RecordRow in EmployeesDataTable.Rows)
    //    {    
    //        //Using Index
    //         // Console.WriteLine("ID: {0}\t Name : {1} \t Country: {2} \t Salary: {3} Date: {4} \t ", RecordRow[0], RecordRow[1], RecordRow[2], RecordRow[3], RecordRow[4]);

    //        //Using Field Name
    //        Console.WriteLine("ID: {0}\t Name : {1} \t Country: {2} \t Salary: {3} Date: {4} \t IsActive:{5} ", 
    //            RecordRow["ID"], RecordRow["Name"], RecordRow["Country"], RecordRow["Salary"], 
    //            RecordRow["Date"], RecordRow["IsActive"]);
       
    //    }

    //    EmployeesDataTable.Select("IsActive = 1").ToList().ForEach(row => 
    //    {
    //        Console.WriteLine("\nActive Employees:\n");
    //        Console.WriteLine("ID: {0}\t Name : {1} \t Country: {2}  Salary: {3} Date: {4}  IsActive:{5} ", 
    //            row["ID"], row["Name"], row["Country"], row["Salary"], 
    //            row["Date"], row["IsActive"]);
    //    });
    //EmployeesDataTable.Select("Country = 'Jordan' OR Country = 'Egypt'").ToList().ForEach(
    //row =>
    //{
    //    Console.WriteLine("\nEmployees from Jordan or Egypt:\n");
    //    Console.WriteLine("ID: {0}\t Name : {1} \t Country: {2} \t Salary: {3} Date: {4}  IsActive:{5} ", 
    //        row["ID"], row["Name"], row["Country"], row["Salary"], 
    //        row["Date"], row["IsActive"]);
    //});

    //    EmployeesDataTable.Select("Country = 'Jordan'").ToList().ForEach(
    // row =>
    // {
    //     Console.WriteLine("\nEmployees from Jordan:\n");
    //     var id = row.IsNull("ID") ? "null" : row["ID"].ToString();
    //     var name = row.IsNull("Name") ? "null" : row["Name"].ToString();
    //     var country = row.IsNull("Country") ? "null" : row["Country"].ToString();
    //     var salary = row.IsNull("Salary") ? "null" : row["Salary"].ToString();
    //     var date = row.IsNull("Date") ? "null" : row["Date"].ToString();
    //     var isActive = row.IsNull("IsActive") ? "null" : row["IsActive"].ToString();

    //     Console.WriteLine("ID: {0}\t Name : {1} \t Country: {2} \t Salary: {3} Date: {4}  IsActive:{5} ",
    //         id, name, country, salary, date, isActive);
    // });

    //    EmployeesDataTable.Select("salary > 1000").ToList().ForEach(row => 
    //    {
    //        Console.WriteLine("\nEmployees with Salary greater than 1000:\n");
    //        Console.WriteLine("ID: {0}\t Name : {1} \t Country: {2} \t Salary: {3} Date: {4} \t IsActive:{5} ", 
    //            row["ID"], row["Name"], row["Country"], row["Salary"], 
    //            row["Date"], row["IsActive"]);
    //    });

       


    //    int totalEmployees = EmployeesDataTable.Rows.Count;
    //    Console.WriteLine("\nTotal Employees: {0}", totalEmployees);
    //    // Using LINQ to get the count of active employees


    //    int TotalCountries = EmployeesDataTable.AsEnumerable()
    //        .Select(row => row.Field<string>("Country")).Distinct().Count();
    //    Console.WriteLine("Total Countries: {0}", TotalCountries);

    //    double totalSalary = EmployeesDataTable.AsEnumerable()
    //        .Sum(row => row.Field<double>("Salary"));
    //    Console.WriteLine("Total Salary: {0}", totalSalary);

    //    double averageSalary = EmployeesDataTable.AsEnumerable()
    //        .Average(row => row.Field<double>("Salary"));
    //    Console.WriteLine("Average Salary: {0}", averageSalary);

    //    double maxSalary = EmployeesDataTable.AsEnumerable()
    //        .Max(row => row.Field<double>("Salary"));   
    //    Console.WriteLine("Max Salary: {0}", maxSalary);

    //    //employees list sorted by ID descending
    //    //
    //    Console.WriteLine("\nEmployees List Sorted by ID Descending:\n");
    //    EmployeesDataTable.AsEnumerable()
    //        .OrderByDescending(row => row.Field<int>("ID"))
    //        .ToList()
    //        .ForEach(row =>
    //        {
    //            Console.WriteLine("ID: {0}\t Name : {1} \t Country: {2} \t Salary: {3} Date: {4}  IsActive:{5} ", 
    //                row["ID"], row["Name"], row["Country"], row["Salary"], 
    //                row["Date"], row["IsActive"]);
    //        });

    //    //employees list sorted by ID ascending
    //    Console.WriteLine("\nEmployees List Sorted by ID Ascending:\n");
    //    EmployeesDataTable.AsEnumerable()
    //        .OrderBy(row => row.Field<int>("ID"))
    //        .ToList()
    //        .ForEach(row =>
    //        {
    //            Console.WriteLine("ID: {0}\t Name : {1} \t Country: {2} \t Salary: {3} Date: {4}  IsActive:{5} ", 
    //                row["ID"], row["Name"], row["Country"], row["Salary"], 
    //                row["Date"], row["IsActive"]);
    //        });

    //    //employees list sorted by Salary descending
    //    Console.WriteLine("\nEmployees List Sorted by Salary Descending:\n");
    //    EmployeesDataTable.AsEnumerable()
    //        .OrderByDescending(row => row.Field<double>("Salary"))
    //        .ToList()
    //        .ForEach(row =>
    //        {
    //            Console.WriteLine("ID: {0}\t Name : {1} \t Country: {2} \t Salary: {3} Date: {4}  IsActive:{5} ", 
    //                row["ID"], row["Name"], row["Country"], row["Salary"], 
    //                row["Date"], row["IsActive"]);
    //        });

    //    //employees list sorted by name ascending
    //    Console.WriteLine("\nEmployees List Sorted by Name Ascending:\n");
    //    EmployeesDataTable.AsEnumerable()
    //        .OrderBy(row => row.Field<string>("Name"))
    //        .ToList()
    //        .ForEach(row =>
    //        {
    //            Console.WriteLine("ID: {0}\t Name : {1} \t Country: {2} \t Salary: {3} Date: {4}  IsActive:{5} ", 
    //                row["ID"], row["Name"], row["Country"], row["Salary"], 
    //                row["Date"], row["IsActive"]);
    //        });

    //    // delete a row by ID
    //    Console.WriteLine("\nDeleting Employee with ID 2:\n");
    //    DataRow[] rowsToDelete = EmployeesDataTable.Select("ID = 2");
    //    if (rowsToDelete.Length > 0)
    //    {
    //        EmployeesDataTable.Rows.Remove(rowsToDelete[0]);
    //        Console.WriteLine("Employee with ID 2 deleted successfully.");
    //    }
    //    else
    //    {
    //        Console.WriteLine("Employee with ID 2 not found.");
    //    }

    //    // delete a row by ID asking the user
    //    Console.WriteLine("\nEnter the ID of the employee to delete:");
    //    int idToDelete;
    //    while (!int.TryParse(Console.ReadLine(), out idToDelete) || idToDelete <= 0)
    //    {
    //        Console.WriteLine("Invalid input. Please enter a valid employee ID to delete:");
    //    }
    //    DataRow[] rowsToDeleteByUser = EmployeesDataTable.Select($"ID = {idToDelete}");
    //    if (rowsToDeleteByUser.Length > 0)
    //    {
    //        EmployeesDataTable.Rows.Remove(rowsToDeleteByUser[0]);
    //        Console.WriteLine($"Employee with ID {idToDelete} deleted successfully.");
    //    }
    //    else
    //    {
    //        Console.WriteLine($"Employee with ID {idToDelete} not found.");
    //    }

    //    // display the updated list of employees
    //    Console.WriteLine("\nUpdated Employees List:\n");
    //    Console.WriteLine("\nEmployees List:\n");

    //    foreach (DataRow RecordRow in EmployeesDataTable.Rows)
    //    {
    //        //Using Index
    //        Console.WriteLine( "ID: {0}\t Name : {1} \t Country: {2} \t Salary: {3} Date: {4} \t IsActive:{5} ", 
    //            RecordRow["ID"], RecordRow["Name"], RecordRow["Country"], RecordRow["Salary"], 
    //            RecordRow["Date"], RecordRow["IsActive"]);

    //    }

    //    // Update a row by ID asking the user
    //    Console.WriteLine("\nEnter the ID of the employee to update:");
    //    int idToUpdate;
    //    while (!int.TryParse(Console.ReadLine(), out idToUpdate) || idToUpdate <= 0)
    //    {
    //        Console.WriteLine("Invalid input. Please enter a valid employee ID to update:");
    //    }
    //    DataRow[] rowsToUpdate = EmployeesDataTable.Select($"ID = {idToUpdate}");
    //    if (rowsToUpdate.Length > 0)
    //                {
    //        DataRow rowToUpdate = rowsToUpdate[0];
    //        Console.WriteLine($"Updating Employee with ID {idToUpdate}. Please enter new values (leave blank to keep current value):");
    //        Console.Write("Name: ");
    //        string newName = Console.ReadLine();
    //        if (!string.IsNullOrEmpty(newName)) rowToUpdate["Name"] = newName;
    //        Console.Write("Country: ");
    //        string newCountry = Console.ReadLine();
    //        if (!string.IsNullOrEmpty(newCountry)) rowToUpdate["Country"] = newCountry;
    //        Console.Write("Salary: ");
    //        string salaryInput = Console.ReadLine();
    //        if (double.TryParse(salaryInput, out double newSalary)) rowToUpdate["Salary"] = newSalary;
    //        Console.Write("IsActive (true/false): ");
    //        string isActiveInput = Console.ReadLine();
    //        if (bool.TryParse(isActiveInput, out bool isActive)) rowToUpdate["IsActive"] = isActive;
    //        Console.WriteLine($"Employee with ID {idToUpdate} updated successfully.");
    //    }
    //    else
    //    {
    //        Console.WriteLine($"Employee with ID {idToUpdate} not found.");
    //    }

        //EmployeesDataTable.Clear();

        //Console.WriteLine("\nAll employees have been cleared from the DataTable.");
        //// display the updated list of employees
        //Console.WriteLine("\nUpdated Employees List:\n");
        //Console.WriteLine("\nEmployees List:\n");

        //foreach (DataRow RecordRow in EmployeesDataTable.Rows)
        //{
        //    //Using Index
        //    Console.WriteLine("ID: {0}\t Name : {1} \t Country: {2} \t Salary: {3} Date: {4} \t IsActive:{5} ",
        //        RecordRow["ID"], RecordRow["Name"], RecordRow["Country"], RecordRow["Salary"],
        //        RecordRow["Date"], RecordRow["IsActive"]);

        //}

        DataView Empview = EmployeesDataTable.DefaultView;


         Console.WriteLine("\nEmployees list From data view:\n");
        for(int i = 0; i < Empview.Count; i++)
        {
            Console.WriteLine("ID: {0}\t Name : {1} \t Country: {2} \t Salary: {3}  IsActive:{4} ", 
                Empview[i]["ID"], Empview[i]["Name"], Empview[i]["Country"], Empview[i]["Salary"], Empview[i]["IsActive"]);
        }


        // Sort the DataView by Salary in descending order
        Empview.Sort = "Salary DESC";
        Console.WriteLine("\nEmployees list From data view sorted by Salary in descending order:\n");
        for (int i = 0; i < Empview.Count; i++)
        {
            Console.WriteLine("ID: {0}\t Name : {1} \t Country: {2} \t Salary: {3}  IsActive:{4} ", 
                Empview[i]["ID"], Empview[i]["Name"], Empview[i]["Country"], Empview[i]["Salary"], Empview[i]["IsActive"]);
        }

        // Sort the DataView by name in descending order
        Empview.Sort = "name DESC";
        Console.WriteLine("\nEmployees list From data view sorted by Name in descending order:\n");
        for (int i = 0; i < Empview.Count; i++)
        {
            Console.WriteLine("ID: {0}\t Name : {1} \t Country: {2} \t Salary: {3}  IsActive:{4} ", 
                Empview[i]["ID"], Empview[i]["Name"], Empview[i]["Country"], Empview[i]["Salary"], Empview[i]["IsActive"]);
        }


        Empview.RowFilter="Country = 'Jordan'or Country = 'egypt'";
        Console.WriteLine("\nEmployees list From data view filtered by Country = 'Jordan' or Country = 'Egypt':\n");
        for (int i = 0; i < Empview.Count; i++)
        {
            Console.WriteLine("ID: {0}\t Name : {1} \t Country: {2} \t Salary: {3}  IsActive:{4} ", 
                Empview[i]["ID"], Empview[i]["Name"], Empview[i]["Country"], Empview[i]["Salary"], Empview[i]["IsActive"]);
        }


        Console.ReadKey();

    }
}