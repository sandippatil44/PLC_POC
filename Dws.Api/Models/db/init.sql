CREATE TABLE IF NOT EXISTS dws_scans
(
    id BIGSERIAL PRIMARY KEY,
    scan_id INTEGER UNIQUE NOT NULL,
    weight REAL,
    length REAL,
    width REAL,
    height REAL,
    read_time TIMESTAMPTZ NOT NULL
);
