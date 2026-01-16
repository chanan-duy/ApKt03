# ApKt03

## Result

```
Running non-async Wait Semaphore Slim:
Completed (24), got: 1048576 bytes; Completed (16), got: 1048576 bytes; Completed (28), got: 1048576 bytes; Completed (22), got: 1048576 bytes; Completed (0), got: 1048576 bytes; Completed (19), got: 1048576 bytes; Completed (14), got: 1048576 bytes; Completed (20), got: 1048576 bytes; Completed (15), got: 1048576 bytes; Completed (25), got: 1048576 bytes; Completed (21), got: 1048576 bytes; Completed (18), got: 1048576 bytes; Completed (3), got: 1048576 bytes; Completed (11), got: 1048576 bytes; Completed (29), got: 1048576 bytes; Completed (26), got: 1048576 bytes; Completed (1), got: 1048576 bytes; Completed (27), got: 1048576 bytes; Completed (4), got: 1048576 bytes; Completed (12), got: 1048576 bytes; Completed (7), got: 1048576 bytes; Completed (2), got: 1048576 bytes; Completed (8), got: 1048576 bytes; Completed (5), got: 1048576 bytes; Completed (13), got: 1048576 bytes; Completed (17), got: 1048576 bytes; Completed (23), got: 1048576 bytes; Completed (10), got: 1048576 bytes; Completed (6), got: 1048576 bytes; Completed (9), got: 1048576 bytes; Completed (31), got: 1048576 bytes; Completed (34), got: 1048576 bytes; Completed (33), got: 1048576 bytes; Completed (30), got: 1048576 bytes; Completed (36), got: 1048576 bytes; Completed (42), got: 1048576 bytes; Completed (37), got: 1048576 bytes; Completed (32), got: 1048576 bytes; Completed (38), got: 1048576 bytes; Completed (44), got: 1048576 bytes; Completed (48), got: 1048576 bytes; Completed (41), got: 1048576 bytes; Completed (40), got: 1048576 bytes; Completed (43), got: 1048576 bytes; Completed (39), got: 1048576 bytes; Completed (47), got: 1048576 bytes; Completed (46), got: 1048576 bytes; Completed (49), got: 1048576 bytes; Completed (45), got: 1048576 bytes; Completed (35), got: 1048576 bytes; 
Took: 11,195ms

Running async Wait Semaphore Slim:
Completed (22), got: 1048576 bytes; Completed (19), got: 1048576 bytes; Completed (12), got: 1048576 bytes; Completed (47), got: 1048576 bytes; Completed (2), got: 1048576 bytes; Completed (13), got: 1048576 bytes; Completed (4), got: 1048576 bytes; Completed (26), got: 1048576 bytes; Completed (5), got: 1048576 bytes; Completed (7), got: 1048576 bytes; Completed (10), got: 1048576 bytes; Completed (8), got: 1048576 bytes; Completed (23), got: 1048576 bytes; Completed (48), got: 1048576 bytes; Completed (21), got: 1048576 bytes; Completed (20), got: 1048576 bytes; Completed (9), got: 1048576 bytes; Completed (49), got: 1048576 bytes; Completed (25), got: 1048576 bytes; Completed (17), got: 1048576 bytes; Completed (24), got: 1048576 bytes; Completed (14), got: 1048576 bytes; Completed (16), got: 1048576 bytes; Completed (11), got: 1048576 bytes; Completed (15), got: 1048576 bytes; Completed (3), got: 1048576 bytes; Completed (18), got: 1048576 bytes; Completed (1), got: 1048576 bytes; Completed (6), got: 1048576 bytes; Completed (0), got: 1048576 bytes; Completed (27), got: 1048576 bytes; Completed (40), got: 1048576 bytes; Completed (43), got: 1048576 bytes; Completed (29), got: 1048576 bytes; Completed (36), got: 1048576 bytes; Completed (35), got: 1048576 bytes; Completed (38), got: 1048576 bytes; Completed (39), got: 1048576 bytes; Completed (32), got: 1048576 bytes; Completed (31), got: 1048576 bytes; Completed (41), got: 1048576 bytes; Completed (45), got: 1048576 bytes; Completed (42), got: 1048576 bytes; Completed (30), got: 1048576 bytes; Completed (33), got: 1048576 bytes; Completed (46), got: 1048576 bytes; Completed (44), got: 1048576 bytes; Completed (28), got: 1048576 bytes; Completed (37), got: 1048576 bytes; Completed (34), got: 1048576 bytes; 
Took: 891ms

Running Prioritized Semaphore Slim:
Running Wait for high (1) ; highPriority? True
Running Wait for high (0) ; highPriority? True
Running Wait for low (2) ; highPriority? False
Running Wait for low (0) ; highPriority? False
Running Wait for low (1) ; highPriority? False
Running Wait for highAgain (0) ; highPriority? True
Running Wait for highAgain (1) ; highPriority? True
Running Wait for highAgain (2) ; highPriority? True
Running Wait for highAgain (3) ; highPriority? True
Running Wait for lowAgain (0) ; highPriority? False
Running Wait for lowAgain (1) ; highPriority? False
Running Wait for lowAgain (2) ; highPriority? False
Completed high (0)
Completed highAgain (1)
Completed high (1)
Completed highAgain (0)
Completed highAgain (3)
Completed highAgain (2)
Completed low (1)
Completed lowAgain (0)
Completed low (0)
Completed low (2)
Completed lowAgain (1)
Completed lowAgain (2)
```
