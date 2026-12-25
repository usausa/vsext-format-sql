select Id, Name from Users u join Orders for system_time from '2026-01-01T00:00:00' to '2026-12-31T23:59:59' as o on o.UserId = u.Id and o.Status = 1
option (fast 10, force order, order group, concat union, loop join, merge join, hash join, optimize for unknown, recompile, maxdop 1)
