# Travel Client

#### _A web-based client for the [Travel API](https://github.com/igl-myrick/TravelApi.Solution)._

#### By _**India Lyon-Myrick**_

## Technologies Used

* _C#_
* _.NET_
* _Git_

## Description

_A website designed to interface with the [Travel API](https://github.com/igl-myrick/TravelApi.Solution). The website features a homepage, with links to a page for account management & a page containing travel reviews that have been posted. Before accessing the Reviews page, you must register for, and sign in to, an account. From the Reviews page, you can create new reviews or view existing reviews. Each review listed in the API has its own page containing the review's information. From here, reviews can be modified or deleted. The site additionally contains pages for viewing random reviews, the most reviewed destinations, and the highest rated destinations._

## Setup/Installation Requirements

* _You will need [.NET](https://dotnet.microsoft.com/en-us/download/dotnet/6.0) and [Git](https://git-scm.com/downloads/) in order to run the program. Additionally, you will need to install and run the [Travel API](https://github.com/igl-myrick/TravelApi.Solution), which has its own requirements._

_1: Clone the repository to a folder of choice on your machine (by either using the "Code" button on the GitHub page, or in a terminal application using `https://github.com/igl-myrick/TravelClient.Solution`)._

_2: At this point, you will need the [Travel API](https://github.com/igl-myrick/TravelApi.Solution) installed and running in a terminal._

_3: Using a terminal application such as Git Bash or Windows Command Prompt, navigate to the top level of the program folder, then into the `TravelClient` folder._

_4: When the program is running, navigate to `https://localhost:7118` to view and use the website._

## Known Bugs

* _After making an API call which modifies the database (namely through the POST, PUT, and DELETE routes), the user has to refresh the page for the new information to show up._