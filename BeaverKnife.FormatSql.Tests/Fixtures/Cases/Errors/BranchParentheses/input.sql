SELECT Id
FROM Users
WHERE Age >= 20
/*% if (names.Length > 0) { */
    AND (Name IN /*@ names */('a')
/*% } else { */
    AND ((Name IS NULL)
/*% } */
)
