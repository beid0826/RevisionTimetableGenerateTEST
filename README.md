# TimetableGenerateTEST
# My program is, as described in my analysis, aiming to create an efficient timetable system that helps students revise.
# Overall this program is a revision scheduling tool that helps users plan their study sessions by selecting a subject, rating their confidence level for each topic, and allocating their study time on a weekly timetable.The program then assigns tasks to each time slot based on the topic confidence level rating, start date, and deadline, and also assigns tests at specific intervals.The final timetable is displayed as a grid on the screen, showing topics and assigned tasks in the chosen study period cell, along with the possibility of achieving the user's target grade.
# Therefore my program can be split into 4 stages:
# • Input information(subject, current grade, target grade, revision start date, deadline, study time)
# • Gives confident level rating for each topic
# • Assign tasks based on ratings and chosen study periods to final timetable.
# • Display final timetable

## The "math" file: 
# This file contains information about the subject of math. The topics are divided under the 'topic' category, and under each topic is the name of the topic itself. The name of the task type for each topic (Understanding, Memorise, Practice) is listed below the topic name. Each 23 topic has corresponding tasks that the program will randomly select and assign to the final timetable. These tasks can be adjusted or added to provide a variety of task options.
# How the file will be used: The file will be used before the Topic rating form is opened, or when the "submit details" button is clicked on the initial form. Based on the user's chosen subject, the program will read the topic names from the file and list them on the form for the user to choose their confidence level for each topic. The program will also read the corresponding task type for each topic and add them to the possible task type list in the cTopic class. Each task type will then be read and added to the "tasks" list. Finally, the topics will be stored in Topiclist as a list for the subject.

## “Initialinfo” file
# The file is initially set to be an empty text file. This file will store the initial information that the user enters from the initial form when they click the “submit details” button on the form. For example: User set: Subject as “math”, Current grade as “A”, Target grade as”A*”, Revision start date as “17 April 2023”, Revision deadline as “27 April 2023” This will be store in file as: math A 24 A* 17 April 2023 27 April 2023
# How the file will be used: The attributes of the subject will be read from this file when the user clicks the "submit details" button on the initial form. These attributes will be used for allocating further program tasks and creating the timetable grid.
