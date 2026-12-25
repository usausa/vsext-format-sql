SELECT
    'it''s  a',
    N'x',
    E'a\nb',
    q'[it''s  a]',
    $$a  'b'$$,
    'a
  b' AS Text,
    'a'
        'b' AS Joined
FROM Users
WHERE
    Name = '--  x'
    AND Kind = '/* y */'
