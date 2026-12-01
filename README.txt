QUEUE SIMULATOR (C#)
====================
Run:   1) install the .NET 8 SDK (or newer)   2) open this folder in VS Code   3) in the terminal run:  dotnet run
       The browser opens http://localhost:5000 (if not, open it yourself). Press Ctrl+C in the terminal to stop.
       Stop any older copy first (only one program can use port 5000).

FOLDERS (UI and logic are separate and independent)
  wwwroot/index.html        UI ONLY. Draws inputs, tables, Gantt chart and graphs. It does no calculation.
  Program.cs                Connects the UI to the logic (two web addresses: /api/preview and /api/run).
  Logic/Models.cs           Plain data classes (Settings, Customer, Segment, results). No calculation.
  Logic/Distributions.cs    Random numbers -> times: Poisson table + lookup, Exponential, Uniform, Normal.
  Logic/Scheduler.cs        Who uses which server and when: FIFO, priority, preemptive priority.
  Logic/Statistics.cs       Averages, utilization, queue length, server-wise table, "what if more servers".
  Logic/Recommendations.cs  The advice cards.
  Logic/Simulator.cs        Calls the parts above in order: make customers -> schedule -> statistics -> advice.

REUSING THE PARTS
  Each class in Logic can be used alone. Example: Scheduler.Run(customers, servers, priority, preemptive, null, 0)
  schedules any list of customers; Stats.Average / Stats.SystemUtilization work on any finished schedule;
  Simulator.Run(settings, customers) repeats a run with the same customers.
