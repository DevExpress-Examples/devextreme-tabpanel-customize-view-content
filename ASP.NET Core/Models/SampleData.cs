namespace ASP.NET_Core.Models;

public static class SampleData {
    public static readonly PopulationData[] PopulationData = new[] {
        new PopulationData { Arg = 1950, Val = 2525778669 },
        new PopulationData { Arg = 1960, Val = 3026002942 },
        new PopulationData { Arg = 1970, Val = 3691172616 },
        new PopulationData { Arg = 1980, Val = 4449048798 },
        new PopulationData { Arg = 1990, Val = 5320816667 },
        new PopulationData { Arg = 2000, Val = 6127700428 },
        new PopulationData { Arg = 2010, Val = 6916183482 }
    };

    public static readonly Customer[] Customers = new[] {
        new Customer {
            ID = 1,
            CompanyName = "Super Mart of the West",
            Address = "702 SW 8th Street",
            City = "Bentonville",
            State = "Arkansas",
            Zipcode = 72716,
            Phone = "(800) 555-2797",
            Fax = "(800) 555-2171",
            Website = "http://www.nowebsitesupermart.com"
        },
        new Customer {
            ID = 2,
            CompanyName = "Electronics Depot",
            Address = "2455 Paces Ferry Road NW",
            City = "Atlanta",
            State = "Georgia",
            Zipcode = 30339,
            Phone = "(800) 595-3232",
            Fax = "(800) 595-3231",
            Website = "http://www.nowebsitedepot.com"
        },
        new Customer {
            ID = 3,
            CompanyName = "K&S Music",
            Address = "1000 Nicllet Mall",
            City = "Minneapolis",
            State = "Minnesota",
            Zipcode = 55403,
            Phone = "(612) 304-6073",
            Fax = "(612) 304-6074",
            Website = "http://www.nowebsitemusic.com"
        },
        new Customer {
            ID = 4,
            CompanyName = "Tom's Club",
            Address = "999 Lake Drive",
            City = "Issaquah",
            State = "Washington",
            Zipcode = 98027,
            Phone = "(800) 955-2292",
            Fax = "(800) 955-2293",
            Website = "http://www.nowebsitetomsclub.com"
        },
        new Customer {
            ID = 5,
            CompanyName = "E-Mart",
            Address = "3333 Beverly Rd",
            City = "Hoffman Estates",
            State = "Illinois",
            Zipcode = 60179,
            Phone = "(847) 286-2500",
            Fax = "(847) 286-2501",
            Website = "http://www.nowebsiteemart.com"
        },
        new Customer {
            ID = 6,
            CompanyName = "Walters",
            Address = "200 Wilmot Rd",
            City = "Deerfield",
            State = "Illinois",
            Zipcode = 60015,
            Phone = "(847) 940-2500",
            Fax = "(847) 940-2501",
            Website = "http://www.nowebsitewalters.com"
        },
        new Customer {
            ID = 7,
            CompanyName = "StereoShack",
            Address = "400 Commerce S",
            City = "Fort Worth",
            State = "Texas",
            Zipcode = 76102,
            Phone = "(817) 820-0741",
            Fax = "(817) 820-0742",
            Website = "http://www.nowebsiteshack.com"
        },
        new Customer {
            ID = 8,
            CompanyName = "Circuit Town",
            Address = "2200 Kensington Court",
            City = "Oak Brook",
            State = "Illinois",
            Zipcode = 60523,
            Phone = "(800) 955-2929",
            Fax = "(800) 955-9392",
            Website = "http://www.nowebsitecircuittown.com"
        },
        new Customer {
            ID = 9,
            CompanyName = "Premier Buy",
            Address = "7601 Penn Avenue South",
            City = "Richfield",
            State = "Minnesota",
            Zipcode = 55423,
            Phone = "(612) 291-1000",
            Fax = "(612) 291-2001",
            Website = "http://www.nowebsitepremierbuy.com"
        },
        new Customer {
            ID = 10,
            CompanyName = "ElectrixMax",
            Address = "263 Shuman Blvd",
            City = "Naperville",
            State = "Illinois",
            Zipcode = 60563,
            Phone = "(630) 438-7800",
            Fax = "(630) 438-7801",
            Website = "http://www.nowebsiteelectrixmax.com"
        },
        new Customer {
            ID = 11,
            CompanyName = "Video Emporium",
            Address = "1201 Elm Street",
            City = "Dallas",
            State = "Texas",
            Zipcode = 75270,
            Phone = "(214) 854-3000",
            Fax = "(214) 854-3001",
            Website = "http://www.nowebsitevideoemporium.com"
        },
        new Customer {
            ID = 12,
            CompanyName = "Screen Shop",
            Address = "1000 Lowes Blvd",
            City = "Mooresville",
            State = "North Carolina",
            Zipcode = 28117,
            Phone = "(800) 445-6937",
            Fax = "(800) 445-6938",
            Website = "http://www.nowebsitescreenshop.com"
        }
    };

    public static readonly Appointment[] Appointments = new[] {
        new Appointment {
            Text = "Website Re-Design Plan",
            StartDate = "2017-05-22T06:30:00.000Z",
            EndDate = "2017-05-22T08:30:00.000Z"
        },
        new Appointment {
            Text = "Book Flights to San Fran for Sales Trip",
            StartDate = "2017-05-22T09:00:00.000Z",
            EndDate = "2017-05-22T10:00:00.000Z",
            AllDay = true
        },
        new Appointment {
            Text = "Install New Router in Dev Room",
            StartDate = "2017-05-22T11:30:00.000Z",
            EndDate = "2017-05-22T12:30:00.000Z"
        },
        new Appointment {
            Text = "Approve Personal Computer Upgrade Plan",
            StartDate = "2017-05-23T07:00:00.000Z",
            EndDate = "2017-05-23T08:00:00.000Z"
        },
        new Appointment {
            Text = "Final Budget Review",
            StartDate = "2017-05-23T09:00:00.000Z",
            EndDate = "2017-05-23T10:35:00.000Z"
        },
        new Appointment {
            Text = "New Brochures",
            StartDate = "2017-05-23T11:30:00.000Z",
            EndDate = "2017-05-23T12:45:00.000Z"
        },
        new Appointment {
            Text = "Install New Database",
            StartDate = "2017-05-24T06:45:00.000Z",
            EndDate = "2017-05-24T08:15:00.000Z"
        },
        new Appointment {
            Text = "Approve New Online Marketing Strategy",
            StartDate = "2017-05-24T09:00:00.000Z",
            EndDate = "2017-05-24T11:00:00.000Z"
        },
        new Appointment {
            Text = "Upgrade Personal Computers",
            StartDate = "2017-05-24T12:15:00.000Z",
            EndDate = "2017-05-24T13:30:00.000Z"
        },
        new Appointment {
            Text = "Customer Workshop",
            StartDate = "2017-05-25T08:00:00.000Z",
            EndDate = "2017-05-25T09:00:00.000Z",
            AllDay = true
        },
        new Appointment {
            Text = "Prepare 2015 Marketing Plan",
            StartDate = "2017-05-25T08:00:00.000Z",
            EndDate = "2017-05-25T10:30:00.000Z"
        },
        new Appointment {
            Text = "Brochure Design Review",
            StartDate = "2017-05-25T11:00:00.000Z",
            EndDate = "2017-05-25T12:30:00.000Z"
        },
        new Appointment {
            Text = "Create Icons for Website",
            StartDate = "2017-05-26T07:00:00.000Z",
            EndDate = "2017-05-26T08:30:00.000Z"
        },
        new Appointment {
            Text = "Upgrade Server Hardware",
            StartDate = "2017-05-26T11:30:00.000Z",
            EndDate = "2017-05-26T13:00:00.000Z"
        },
        new Appointment {
            Text = "Submit New Website Design",
            StartDate = "2017-05-26T13:30:00.000Z",
            EndDate = "2017-05-26T15:00:00.000Z"
        },
        new Appointment {
            Text = "Launch New Website",
            StartDate = "2017-05-26T09:20:00.000Z",
            EndDate = "2017-05-26T11:00:00.000Z"
        }
    };
}
