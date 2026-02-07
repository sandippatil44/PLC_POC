CREATE TABLE IF NOT EXISTS dws_scans
(
    id SERIAL PRIMARY KEY,
    scan_id INT UNIQUE,
    weight REAL,
    length REAL,
    width REAL,
    height REAL,
    read_time TIMESTAMP,
    image_path TEXT,
    image_status VARCHAR(20)
);

CREATE TABLE IF NOT EXISTS dws_leader_lock
(
    id INT PRIMARY KEY,
    locked_by TEXT,
    locked_at TIMESTAMPTZ
);

INSERT INTO dws_leader_lock (id) VALUES (1)
ON CONFLICT DO NOTHING;
