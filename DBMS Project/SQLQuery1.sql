create database quiz
use quiz
create table teacher(
t_id int identity(1,1)primary key,
username varchar(200) not null,
password varchar(200) not null
)
INSERT INTO teacher (username, password)
VALUES ('teacher1', 'password123');

create table question(
Q_id int identity(1,1) primary key,
qno varchar(10) not null,
qset varchar(10) not null,
ques varchar(500) not null,
opA varchar(500) not null,
opB varchar(500) not null,
opC varchar(500) not null,
opD varchar(500) not null,
ans varchar(500) not null,
Topic varchar(500) not null
)
create table student(
rollno int identity(1,1)primary key,
password varchar(200), 
username varchar(200),
Name varchar(500) not null,
Gender varchar(12) not null,
Contact_No varchar(11) not null,
Email varchar(50) not null,
Address varchar(200) not null)
alter table student add age int;

create table test(t_id int identity primary key, qid int,s_id int, FOREIGN KEY (qid) REFERENCES question(Q_id),FOREIGN KEY (s_id) REFERENCES student(rollno))
drop table test
create table stdresult(Roll_No int,
Name varchar(500) not null,
Gender varchar(12) not null,
Ques_Set varchar(10) not null,
Ques_Topic varchar(200) not null,
Marks_Obtained int, Questions_Attempted int, Total_Questions int,

FOREIGN KEY (Roll_No) REFERENCES student(rollno),

)
ALTER TABLE stdresult 
ADD Ques_Set varchar(10) NOT NULL,
    Ques_Topic varchar(200) NOT NULL;

alter table stdresult add ques_id int,FOREIGN KEY (ques_id) REFERENCES question(Q_id); 

INSERT INTO student (password, username, Name, Gender, Contact_No, Email, Address)
VALUES ('student123', 'johndoe','John Doe', 'Male', '12345678901', 'john.doe@example.com', '123 Main Street');

select*from student

select* from question
select* from stdresult
select* from test

SELECT DISTINCT Ques_Set, Ques_Topic
FROM stdresult
WHERE Roll_No = (SELECT rollno FROM student WHERE username = 'johndoe');
delete from stdresult where Ques_Set='';
SELECT 1 
                   FROM stdresult 
                   WHERE Roll_No = (SELECT rollno FROM student WHERE username = 'johndoe') 
                   AND Ques_Set = '1' AND Ques_Topic = 'ab';
delete from student where Name='faiza';