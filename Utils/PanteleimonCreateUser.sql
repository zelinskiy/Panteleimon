-- Run once as a superuser: psql -h localhost -U postgres -f Utils/PanteleimonCreateUser.sql
-- Local development only.
CREATE ROLE "PanteleimonApiUser" LOGIN PASSWORD 'Password';

CREATE DATABASE "PanteleimonDev" OWNER "PanteleimonApiUser";
CREATE DATABASE "PanteleimonTest" OWNER "PanteleimonApiUser";

-- postgis is not a trusted extension, so the application user cannot create it.
\connect PanteleimonDev
CREATE EXTENSION postgis;

\connect PanteleimonTest
CREATE EXTENSION postgis;
