\set ON_ERROR_STOP on
\echo 'Users'
COPY Users (Id, Name) FROM stdin;
1	a  b
2	(c
\.

SELECT 1;
