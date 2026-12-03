--
-- PostgreSQL database dump
-- pg_dump --schema-only --no-owner --no-privileges --host=localhost --port=5432  --username=postgres  --dbname=postgres  --file=database_schema.sql

\restrict mmUPD4F4Swz7xGtZyfSqPWdRfnSmZcma67kIaa9xqz2ga830C2AqckzvRNwWeNd

-- Dumped from database version 18.6
-- Dumped by pg_dump version 18.6

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: Tasks; Type: TABLE; Schema: public; Owner: -
--

CREATE TABLE public."Tasks" (
    "ID" integer NOT NULL,
    "Title" character varying(255),
    "Description" text,
    "Status" character varying(50),
    "Priority" character varying,
    "CreatedAt" timestamp without time zone,
    "DueDate" timestamp without time zone
);


--
-- Name: Tasks_ID_seq; Type: SEQUENCE; Schema: public; Owner: -
--

ALTER TABLE public."Tasks" ALTER COLUMN "ID" ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public."Tasks_ID_seq"
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: Tasks Tasks_pkey; Type: CONSTRAINT; Schema: public; Owner: -
--

ALTER TABLE ONLY public."Tasks"
    ADD CONSTRAINT "Tasks_pkey" PRIMARY KEY ("ID");


--
-- PostgreSQL database dump complete
--

\unrestrict mmUPD4F4Swz7xGtZyfSqPWdRfnSmZcma67kIaa9xqz2ga830C2AqckzvRNwWeNd

