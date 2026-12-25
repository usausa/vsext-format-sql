CREATE FUNCTION CountUsers(age int)  RETURNS bigint AS $$
  SELECT COUNT(*) FROM Users WHERE Age>=age;
$$ LANGUAGE sql;
CREATE TRIGGER UpdateOrders   AFTER UPDATE ON Users
BEGIN
  UPDATE Orders SET Name=NEW.Name WHERE UserId=NEW.Id;
END;
SELECT CountUsers(20);
